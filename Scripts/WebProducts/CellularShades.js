let designIdOri = "2";
let itemAction;
let headerId;
let orderId;
let orderStatus;
let itemId;
let designId;
let customerId;
let companyId;
let companyDetailId;
let loginId;
let roleAccess;
let priceAccess;

initMain();

async function initMain() {
    const urlParams = new URLSearchParams(window.location.search);
    const sessionId = urlParams.get("boos");

    if (!sessionId) return redirectOrder();

    const response = await fetch("/Order/Method.aspx/StringData", {
        method: "POST",
        headers: { "Content-Type": "application/json; charset=utf-8" },
        body: JSON.stringify({ type: "OrderContext", dataId: sessionId })
    });

    const result = await response.json();
    if (!result?.d) return redirectOrder();

    const params = new URLSearchParams(result.d);

    itemAction = params.get("do");
    headerId = params.get("orderid");
    itemId = params.get("itemid");
    designId = params.get("dtype");
    loginId = params.get("uid");

    if (!headerId) return redirectOrder();

    updateLinkDetail(headerId);

    if (!itemAction || !designId || !loginId || designId !== designIdOri) {
        return window.location.href = `/order/detail?orderid=${headerId}`;
    }

    getFormAction(itemAction);

    await Promise.all([
        getOrderHeader(headerId),
        getDesignName(designId),
        getCompanyOrder(headerId),
        getCompanyDetailOrder(headerId),
        getRoleAccess(loginId),
        getPriceAccess(loginId)
    ]);

    if (itemAction === "create") {
        await bindBlindType(designId);
        visiblePageDetail("", "", "");
        controlForm(false);
        loaderPage(itemAction);
    } else if (["edit", "view", "copy"].includes(itemAction)) {
        await bindItemOrder(itemId, companyDetailId, orderStatus, roleAccess, itemAction);
        controlForm(itemAction === "view", itemAction === "edit", itemAction === "copy");
    }
}
async function bindItemOrder(itemId, companyDetailId, orderStatus, roleAccess, action) {
    try {
        const response = await $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ItemDetail",
            data: JSON.stringify({ itemId, companyDetailId, orderStatus, roleAccess, action }),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        });

        const data = response.d;

        fillSelect("#blindtype", data.BlindTypes);
        fillSelect("#controltype", data.ControlTypes);
        fillSelect("#colourtype", data.ColourTypes);
        fillSelect("#mounting", data.Mountings);
        fillSelect("#fabrictype", data.Fabrics);
        fillSelect("#fabrictypeb", data.Fabrics);
        fillSelect("#fabriccolour", data.FabricColours);
        fillSelect("#fabriccolourb", data.FabricColoursB);
        fillSelect("#remote", data.Chains);

        document.getElementById("divloader").style.display = "none";
        document.getElementById("divorder").style.display = "";

        setFormValues(data.ItemData);

        visiblePageDetail(data.ItemData.BlindType, data.ItemData.ControlType, data.ItemData.ProductId);
        visibleCustomCordLength(data.ItemData.ControlLength);
    } catch (error) {
        document.getElementById("divloader").style.display = "none";
    }
}

function getFormAction(itemAction) {
    const pageAction = document.getElementById("pageaction");
    const submitButton = document.getElementById("submit");

    const pageActionMap = {create: "Add Item", edit: "Edit Item", view: "View Item", copy: "Copy Item"};

    if (pageAction) {
        pageAction.innerText = pageActionMap[itemAction] || "";
    }
    if (submitButton) {
        submitButton.innerText = getSubmitButtonText(itemAction);
    }
}
function getSubmitButtonText(itemAction) {
    const actionMap = {create: "Save Item", edit: "Update Item", view: "Update Item", copy: "Save Item (Copy)"};
    return actionMap[itemAction] || "Submit";
}
function getOrderHeader(headerId) {
    return new Promise((resolve, reject) => {
        if (!headerId) return resolve();

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/GetOrderHeader",
            data: JSON.stringify({ headerId }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: ({ d }) => {
                orderId = d.OrderId || "-";
                customerId = d.CustomerId || "-";
                orderStatus = d.OrderStatus || "-";

                document.getElementById("orderid").innerText = d.OrderId || "-";
                document.getElementById("ordernumber").innerText = d.OrderNumber || "-";
                document.getElementById("ordername").innerText = d.OrderName || "-";

                resolve(d);
            },
            error: reject
        });
    });
}
function getCompanyOrder(headerId) {
    return new Promise((resolve, reject) => {
        companyId = "";

        if (!headerId) {
            resolve();
            return;
        }

        const type = "CompanyOrder";
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: headerId }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                companyId = response.d.trim();
                resolve();
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function getCompanyDetailOrder(headerId) {
    return new Promise((resolve, reject) => {
        companyDetailId = "";

        if (!headerId) {
            resolve();
            return;
        }

        const type = "CompanyDetailOrder";
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: headerId }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                companyDetailId = response.d.trim();
                resolve();
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function getRoleAccess(loginId) {
    return new Promise((resolve, reject) => {
        roleAccess = "";

        if (!loginId) {
            resolve();
            return;
        }

        const type = "RoleAccess";
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: loginId }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                roleAccess = response.d.trim();
                resolve();
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function getPriceAccess(loginId) {
    return new Promise((resolve, reject) => {
        priceAccess = "";

        if (!loginId) {
            resolve();
            return;
        }

        const type = "CustomerPriceAccess";
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: loginId }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                priceAccess = response.d.trim();
                resolve();
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function getCompanyName(companyId) {
    if (!companyId) return;

    const type = "CompanyName";
    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: companyId }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                resolve(response.d);
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function getCompanyDetailName(companyDetailId) {
    if (!companyDetailId) return;

    const type = "CompanyDetailName";
    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: companyDetailId }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                resolve(response.d);
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function getDesignName(designType) {
    return new Promise((resolve, reject) => {
        const cardTitle = document.getElementById("cardtitle");
        cardTitle.textContent = "";

        if (!designType) {
            resolve();
            return;
        }

        const type = "DesignName";
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: designType }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                const designName = response.d.trim();
                cardTitle.textContent = designName;
                resolve();
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function getBlindName(blindType) {
    if (!blindType) return;

    const type = "BlindName";
    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: blindType }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                resolve(response.d);
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function getControlName(controlType) {
    if (!controlType) return;

    const type = "ControlName";
    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: controlType }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                resolve(response.d);
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}

function bindBlindType(designType) {
    return new Promise((resolve, reject) => {
        const blindtype = document.getElementById("blindtype");
        blindtype.innerHTML = "";

        if (!designType) {
            const selectedValue = blindtype.value || "";
            Promise.all([
                bindMounting(selectedValue),
                bindControlType(selectedValue)
            ]).then(resolve).catch(reject);
            return;
        }

        const listData = {type: "BlindTypeCS", companydetailid: companyDetailId, designtype: designType, orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    blindtype.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        blindtype.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        blindtype.add(option);
                    });

                    if (response.d.length === 1) {
                        blindtype.selectedIndex = 0;
                    }

                    const selectedValue = blindtype.value || "";
                    Promise.all([
                        bindMounting(selectedValue),
                        bindControlType(selectedValue)
                    ]).then(resolve).catch(reject);
                } else {
                    const selectedValue = blindtype.value || "";
                    Promise.all([
                        bindMounting(selectedValue),
                        bindControlType(selectedValue)
                    ]).then(resolve).catch(reject);
                }
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindControlType(blindType) {
    return new Promise((resolve, reject) => {
        const controltype = document.getElementById("controltype");
        controltype.innerHTML = "";

        if (!blindType) {
            const selectedValue = controltype.value || "";
            Promise.all([
                bindColourType(blindType, selectedValue),
                bindControlColour(designId, selectedValue)
            ]).then(resolve).catch(reject);
            return;
        }

        let listData = {type: "ControlType", companydetailid: companyDetailId, blindtype: blindType, tubetype: '9', orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    controltype.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        controltype.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        controltype.add(option);
                    });

                    if (response.d.length === 1) {
                        controltype.selectedIndex = 0;
                    }

                    const selectedValue = controltype.value || "";
                    Promise.all([
                        bindColourType(blindType, selectedValue),
                        bindControlColour(designId, selectedValue)
                    ]).then(resolve).catch(reject);
                } else {
                    const selectedValue = controltype.value || "";
                    Promise.all([
                        bindColourType(blindType, selectedValue),
                        bindControlColour(designId, selectedValue)
                    ]).then(resolve).catch(reject);
                }
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindColourType(blindType, controlType) {
    return new Promise((resolve, reject) => {
        const colourtype = document.getElementById("colourtype");
        colourtype.innerHTML = "";

        if (!blindType || !controlType) {
            const selectedValue = colourtype.value || "";
            Promise.all([
                visiblePageDetail(blindType, controlType, selectedValue)
            ]).then(resolve).catch(reject);
            return;
        }

        const listData = {type: "ColourType", companydetailid: companyDetailId, blindtype: blindType, tubetype: '9', controltype: controlType, orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    colourtype.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        colourtype.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        colourtype.add(option);
                    });

                    if (response.d.length === 1) {
                        colourtype.selectedIndex = 0;
                    }

                    const selectedValue = colourtype.value || "";
                    Promise.all([
                        visiblePageDetail(blindType, controlType, selectedValue)
                    ]).then(resolve).catch(reject);
                } else {
                    const selectedValue = colourtype.value || "";
                    Promise.all([
                        visiblePageDetail(blindType, controlType, selectedValue)
                    ]).then(resolve).catch(reject);
                }
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindMounting(blindType) {
    return new Promise((resolve, reject) => {
        const mounting = document.getElementById("mounting");

        if (!blindType) {
            resolve();
            return;
        }

        const listData = {type: "Mounting", blindtype: blindType, orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    mounting.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        mounting.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        mounting.add(option);
                    });

                    if (response.d.length === 1) {
                        mounting.selectedIndex = 0;
                    }
                }
                resolve();
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindControlColour(designType, controlType) {
    return new Promise((resolve, reject) => {
        const remote = document.getElementById("remote");
        remote.innerHTML = "";

        if (!designType || !controlType) {
            resolve();
            return;
        }

        const listData = {type: "ControlColour", designtype: designType, controltype: controlType, companydetailid: companyDetailId, orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    remote.innerHTML = "";

                    if (response.d.length > 0) {
                        var defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        remote.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        var option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        remote.add(option);
                    });
                }
                resolve();
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindFabricType(designType) {
    return new Promise((resolve, reject) => {
        const fabrictype = document.getElementById("fabrictype");
        fabrictype.innerHTML = "";

        if (!designType) {
            const selectedValue = fabrictype.value || "";
            Promise.resolve(
                bindFabricColour(selectedValue)
            ).then(resolve).catch(reject);
            return;
        }

        const listData = {type: "FabricTypeByDesign", designtype: designType, companydetailid: companyDetailId, orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    fabrictype.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        fabrictype.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        fabrictype.add(option);
                    });

                    if (response.d.length === 1) {
                        fabrictype.selectedIndex = 0;
                    }

                    const selectedValue = fabrictype.value || "";
                    Promise.resolve(
                        bindFabricColour(selectedValue)
                    ).then(resolve).catch(reject);
                } else {
                    const selectedValue = fabrictype.value || "";
                    Promise.resolve(
                        bindFabricColour(selectedValue)
                    ).then(resolve).catch(reject);
                }
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindFabricTypeB(designType) {
    return new Promise((resolve, reject) => {
        const fabrictypeb = document.getElementById("fabrictypeb");
        fabrictypeb.innerHTML = "";

        if (!designType) {
            const selectedValue = fabrictypeb.value || "";
            Promise.resolve(
                bindFabricColourB(selectedValue)
            ).then(resolve).catch(reject);
            return;
        }

        const listData = {type: "FabricTypeByDesign", designtype: designType, companydetailid: companyDetailId, orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    fabrictypeb.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        fabrictypeb.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        fabrictypeb.add(option);
                    });

                    if (response.d.length === 1) {
                        fabrictypeb.selectedIndex = 0;
                    }

                    const selectedValue = fabrictypeb.value || "";
                    Promise.resolve(
                        bindFabricColourB(selectedValue)
                    ).then(resolve).catch(reject);
                } else {
                    const selectedValue = fabrictypeb.value || "";
                    Promise.resolve(
                        bindFabricColourB(selectedValue)
                    ).then(resolve).catch(reject);
                }
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindFabricColour(fabricType) {
    return new Promise((resolve, reject) => {
        const fabriccolour = document.getElementById("fabriccolour");
        fabriccolour.innerHTML = "";

        if (!fabricType) {
            resolve();
            return;
        }

        const listData = {type: "FabricColour", fabrictype: fabricType, companydetailid: companyDetailId, orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    fabriccolour.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        fabriccolour.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        fabriccolour.add(option);
                    });

                    if (response.d.length === 1) {
                        fabriccolour.selectedIndex = 0;
                    }
                }
                resolve();
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindFabricColourB(fabricType) {
    return new Promise((resolve, reject) => {
        const fabriccolourb = document.getElementById("fabriccolourb");
        fabriccolourb.innerHTML = "";

        if (!fabricType) {
            resolve();
            return;
        }

        const listData = {type: "FabricColour", fabrictype: fabricType, companydetailid: companyDetailId, orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    fabriccolourb.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        fabriccolourb.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        fabriccolourb.add(option);
                    });

                    if (response.d.length === 1) {
                        fabriccolourb.selectedIndex = 0;
                    }
                }
                resolve();
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}

function visiblePageDetail(blindType, controlType, colourType) {
    return new Promise((resolve) => {
        const detail = document.getElementById("divdetail");
        const remote = document.getElementById("divremote");
        const controlposition = document.getElementById("divcordposition");
        const controlpositionb = document.getElementById("divcordpositionb");
        const cordlength = document.getElementById("divcordlength");
        const cordlengthvalue = document.getElementById("divcordlengthvalue");
        const fabday = document.getElementById("divday");
        const fabdays = document.getElementById("divdays");
        const fabnight = document.getElementById("divnight");

        function toggleDisplay(element, show) {
            if (element) element.style.display = show ? "" : "none";
        }

        toggleDisplay(detail, false);
        toggleDisplay(remote, false);
        toggleDisplay(controlposition, false);
        toggleDisplay(controlpositionb, false);
        toggleDisplay(cordlength, false);
        toggleDisplay(cordlengthvalue, false);
        toggleDisplay(fabday, false);
        toggleDisplay(fabdays, false);
        toggleDisplay(fabnight, false);

        if (!colourType) return resolve();

        toggleDisplay(detail, true);

        Promise.all([
            getBlindName(blindType),
            getControlName(controlType)
        ]).then(([blindName, controlName]) => {
            if (blindName === "Day & Night") {
                toggleDisplay(fabday, true);
                toggleDisplay(fabdays, true);
                toggleDisplay(fabnight, true);
            }

            if (controlName === "Corded") {
                toggleDisplay(controlposition, true);
                toggleDisplay(cordlength, true);

                if (blindName === "Day & Night" || blindName === "TDBU") {
                    toggleDisplay(controlposition, false);
                    toggleDisplay(controlpositionb, true);
                }
            } else if (controlName === "DC Motor") {
                toggleDisplay(remote, true);
                toggleDisplay(controlposition, true);                

                if (blindName === "Day & Night" || blindName === "TDBU") {
                    toggleDisplay(controlposition, false);
                    toggleDisplay(controlpositionb, true);
                }
            }
            resolve();
        }).catch(err => {
            resolve();
        });
    });
}
function visibleCustomCordLength(cordLength) {
    return new Promise((resolve) => {
        const thisDiv = document.getElementById("divcordlengthvalue");

        if (!thisDiv) {
            return resolve();
        }

        thisDiv.style.display = (cordLength === "Custom") ? "" : "none";
        resolve();
    });
}

function loaderPage(itemAction) {
    if (itemAction === "create") {
        document.getElementById("divloader").style.display = "none";
        document.getElementById("divorder").style.display = "";
    }
}
function isError(msg) {
    $("#modalError").modal("show");
    document.getElementById("errorMsg").innerHTML = msg;
}
function toggleButtonState(disabled, text) {
    $("#submit").prop("disabled", disabled).css("pointer-events", disabled ? "none" : "auto").text(text);
    $("#cancel").prop("disabled", disabled).css("pointer-events", disabled ? "none" : "auto");
}
function startCountdown(seconds) {
    let countdown = seconds;
    const button = $("#vieworder");

    function updateButton() {
        button.text(`View Order (${countdown}s)`);
        countdown--;

        if (countdown >= 0) {
            setTimeout(updateButton, 1000);
        } else {
            window.location.href = `/order/detail?orderid=${headerId}`;
        }
    }
    updateButton();
}
function controlForm(status, isEditItem, isCopyItem) {
    if (isEditItem === undefined) isEditItem = false;
    if (isCopyItem === undefined) isCopyItem = false;

    document.getElementById("submit").style.display = status ? "none" : "";

    const inputs = ["blindtype", "controltype", "colourtype", "qty", "room", "mounting", "remote", "controlposition", "controllength", "controllengthvalue", "width", "drop", "fabrictype", "fabriccolour", "fabrictypeb", "fabriccolourb", "supply", "notes", "markup"];

    inputs.forEach(id => {
        const inputElement = document.getElementById(id);
        if (inputElement) {
            if (isCopyItem) {
                inputElement.disabled = (id === "blindtype");
            } else if (isEditItem && (id === "qty" || id === "blindtype")) {
                inputElement.disabled = true;
            } else {
                inputElement.disabled = status;
            }
        }
    });
}
function fillSelect(selector, list, selected = null) {
    const el = document.querySelector(selector);
    el.innerHTML = "<option value=''></option>";
    list.forEach(item => {
        const opt = document.createElement("option");
        opt.value = item.Value;
        opt.textContent = item.Text;
        if (selected != null && selected == item.Value) opt.selected = true;
        el.appendChild(opt);
    });
}
function setFormValues(itemData) {
    const mapping = {
        blindtype: "BlindType",
        controltype: "ControlType",
        colourtype: "ProductId",
        qty: "Qty",
        room: "Room",
        remote: "ChainId",
        mounting: "Mounting",
        width: "Width",
        drop: "Drop",
        fabrictype: "FabricId",
        fabriccolour: "FabricColourId",
        fabrictypeb: "FabricIdB",
        fabriccolourb: "FabricColourIdB",
        controlposition: "ControlPosition",
        controllength: "ControlLength",
        controllengthvalue: "ControlLengthValue",
        supply: "Supply",
        notes: "Notes",
        markup: "MarkUp"
    };

    Object.keys(mapping).forEach(id => {
        const el = document.getElementById(id);
        if (!el) return;

        let value = itemData[mapping[id]];
        if (id === "markup" && value === 0) value = "";
        el.value = value || "";
    });

    if (itemAction === "copy") {
        const resetFields = ["room", "notes"];
        resetFields.forEach(id => {
            const el = document.getElementById(id);
            if (el) el.value = "";
        });
    }
}
function submitProcess() {
    toggleButtonState(true, "Processing...");

    const fields = ["blindtype", "controltype", "colourtype", "qty", "room", "mounting", "remote", "controlposition", "controllength", "controllengthvalue", "width", "drop", "fabrictype", "fabriccolour", "fabrictypeb", "fabriccolourb", "supply", "notes", "markup"];

    const formData = {
        headerid: headerId,
        orderid: orderId,
        itemaction: itemAction,
        itemid: itemId,
        designid: designId,
        loginid: loginId,
        rolename: roleAccess,
        companyid: companyId,
        companydetailid: companyDetailId
    };

    fields.forEach(id => { formData[id] = document.getElementById(id).value; });

    $.ajax({
        type: "POST",
        url: "/Order/Method.aspx/CellularShadesProcess",
        data: JSON.stringify({ data: formData }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            const result = response.d.trim();
            if (result === "Success") {
                setTimeout(() => {
                    $('#modalSuccess').modal('show');
                    startCountdown(3);
                }, 500);
            } else {
                isError(result);
                toggleButtonState(false, getSubmitButtonText(itemAction));
            }
        },
        error: function () {
            isError("An error occurred while Processing the item.");
            toggleButtonState(false, getSubmitButtonText(itemAction));
        }
    });
}
function showInfo(type) {
    let info;

    if (type === "Cord Length") {
        info = "<b>Cord Length Information</b>";
        info += "<br /><br />";
        info += "- Standard";
        info += "<br />";
        info += "Our standard pull cord length is 2/3 from your drop.";
        info += "<br /><br />";
        info += "- Custom";
        info += "<br />";
        info += "Minimum custom cord length is 450mm.";
    }
    document.getElementById("spanInfo").innerHTML = info;
}
function redirectOrder() {
    window.location.replace("/order");
}
function updateLinkDetail(myId) {
    const link = document.getElementById("orderDetail");
    if (!link || !headerId) return;

    link.href = `/order/detail?orderid=${myId}`;
}

$("#blindtype").on("change", function () {
    bindMounting($(this).val());
    bindControlType($(this).val());
    document.getElementById("controllength").value = "";
});
$("#controltype").on("change", function () {
    const blindtype = document.getElementById("blindtype").value;

    bindColourType(blindtype, $(this).val());
    bindFabricType(designId);
    bindFabricTypeB(designId);
    bindControlColour(designId, $(this).val());

    document.getElementById("controllength").value = "";
});
$("#colourtype").on("change", function () {
    const blindtype = document.getElementById("blindtype").value;
    const controltype = document.getElementById("controltype").value;

    visiblePageDetail(blindtype, controltype, $(this).val());

    document.getElementById("controllength").value = "";
});
$("#fabrictype").on("change", function () {
    bindFabricColour($(this).val());
});
$("#fabrictypeb").on("change", function () {
    bindFabricColourB($(this).val());
});
$("#controllength").on("change", function () {
    visibleCustomCordLength($(this).val());
});
$("#submit").on("click", submitProcess);
$("#cancel").on("click", () => window.location.href = `/order/detail?orderid=${headerId}`);
$("#vieworder").on("click", () => window.location.href = `/order/detail?orderid=${headerId}`);

document.getElementById("modalSuccess").addEventListener("hide.bs.modal", function () {
    document.activeElement.blur();
    document.body.focus();
});
document.getElementById("modalError").addEventListener("hide.bs.modal", function () {
    document.activeElement.blur();
    document.body.focus();
});
document.getElementById("modalInfo").addEventListener("hide.bs.modal", function () {
    document.activeElement.blur();
    document.body.focus();
});
document.getElementById("modalGallery").addEventListener("hide.bs.modal", function () {
    document.activeElement.blur();
    document.body.focus();
});
document.addEventListener("keydown", function (e) {
    if (e.key === "F10") {
        e.preventDefault();
        document.getElementById("submit").click();
    }
});