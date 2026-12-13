let designIdOri = "1";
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
        visiblePageDetail("", "");
        controlForm(false);
        loaderPage(itemAction);
    } else if (["edit", "view", "copy"].includes(itemAction)) {
        controlForm(itemAction === "view", itemAction === "edit", itemAction === "copy");
        await bindItemOrder(itemId, companyDetailId, orderStatus, roleAccess, itemAction);
    }
}
async function bindItemOrder(itemId, companyDetailId, orderStatus, roleAccess, action) {
    try {
        const response = await $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ItemDetail",
            data: JSON.stringify({itemId, companyDetailId, orderStatus, roleAccess, action}),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        });

        const data = response.d;

        fillSelect("#blindtype", data.BlindTypes);
        fillSelect("#controltype", data.ControlTypes);
        fillSelect("#colourtype", data.ColourTypes);
        fillSelect("#mounting", data.Mountings);
        fillSelect("#subtype", data.SubTypes);

        setFormValues(data.ItemData);

        document.getElementById("divloader").style.display = "none";
        document.getElementById("divorder").style.display = "";

        visiblePageDetail(data.ItemData.ProductId, data.ItemData.SubType);
        visibleCustomCordWandLength("CordLength", data.ItemData.ControlLength, "1");
        visibleCustomCordWandLength("CordLength", data.ItemData.ControlLengthB, "2");
        visibleCustomCordWandLength("WandLength", data.ItemData.WandLength, "1");
        visibleCustomCordWandLength("WandLength", data.ItemData.WandLengthB, "2");
        visibleCutOut(data.ItemData.CutOut, "1");
        visibleCutOut(data.ItemData.CutOutB, "2");
    } catch (error) {
        document.getElementById("divloader").style.display = "none";
    }
}

function getOrderHeader(headerId) {
    return new Promise((resolve, reject) => {
        if (!headerId) return resolve(null);

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/GetOrderHeader",
            data: JSON.stringify({ headerId: headerId }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: ({ d }) => {
                if (!d) {
                    resolve(null);
                    return;
                }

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
function getDesignName(designId) {
    return new Promise((resolve, reject) => {
        const cardTitle = document.getElementById("cardtitle");
        cardTitle.textContent = "";

        if (!designId) {
            resolve();
            return;
        }

        const type = "DesignName";
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: designId }),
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
    if (!blindType) return Promise.resolve(null);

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

function bindBlindType(designType) {
    return new Promise((resolve, reject) => {
        const blindtype = document.getElementById("blindtype");
        blindtype.innerHTML = "";

        if (!designType) {
            const selectedValue = blindtype.value || "";
            Promise.all([
                bindControlType(selectedValue),
                bindMounting(selectedValue),
            ]).then(resolve).catch(reject);
            return;
        }

        const listData = {type: "BlindType", companydetailid: companyDetailId, designtype: designType, orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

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
                        bindControlType(selectedValue),
                        bindMounting(selectedValue),
                    ]).then(resolve).catch(reject);
                } else {
                    const selectedValue = blindtype.value || "";
                    Promise.all([
                        bindControlType(selectedValue),
                        bindMounting(selectedValue),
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
                bindColourType(blindType, selectedValue)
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
                        bindColourType(blindType, selectedValue)
                    ]).then(resolve).catch(reject);
                } else {
                    const selectedValue = controltype.value || "";
                    Promise.all([
                        bindColourType(blindType, selectedValue)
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
                bindSubType(blindType, selectedValue)
            ]).then(resolve).catch(reject);
            return;
        }

        const listData = {type: "ColourType", blindtype: blindType, companydetailid: companyDetailId, tubetype: "9", controltype: controlType, orderstatus: orderStatus, rolename: roleAccess, action: itemAction};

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
                        bindSubType(blindType, selectedValue)
                    ]).then(resolve).catch(reject);
                } else {
                    const selectedValue = colourtype.value || "";
                    Promise.all([
                        bindSubType(blindType, selectedValue)
                    ]).then(resolve).catch(reject);
                }
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindSubType(blindType, colourType) {
    return new Promise((resolve, reject) => {
        const subtype = document.getElementById("subtype");
        subtype.innerHTML = "";

        if (!blindType || !colourType) {
            const selectedValue = subtype.value || "";
            visiblePageDetail(colourType, selectedValue);
            resolve();
            return;
        }

        const listData = {type: "SubType", blindtype: blindType, orderstatus: orderStatus, rolename: roleAccess};

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    subtype.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        subtype.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        subtype.add(option);
                    });

                    if (response.d.length === 1) {
                        subtype.selectedIndex = 0;
                    }

                    const selectedValue = subtype.value || "";
                    Promise.all([
                        visiblePageDetail(colourType, selectedValue)
                    ]).then(resolve).catch(reject);
                } else {
                    const selectedValue = subtype.value || "";
                    Promise.all([
                        visiblePageDetail(colourType, selectedValue)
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

function visiblePageDetail(colourType, subType) {
    return new Promise((resolve) => {
        const detail = document.getElementById("divdetail");
        const markup = document.getElementById("divmarkup");

        const divsToHide = ["divcontroltype", "divfirstblind", "divfirstend", "divsecondblind", "divsecondend", "divcontrolposition", "divtilterposition", "divwidthb", "divdropb", "divcordlength", "divwandlength", "divcordlengthb", "divwandlengthb", "divcordlengthvalue", "divwandlengthvalue", "divcordlengthvalueb", "divwandlengthvalueb", "divcutout", "divcutoutdetail", "divcutoutb", "divcutoutdetailb"].map(id => document.getElementById(id));

        const toggleDisplay = (el, show) => {
            if (el) el.style.display = show ? "" : "none";
        };

        toggleDisplay(detail, false);
        toggleDisplay(markup, false);
        divsToHide.forEach(el => toggleDisplay(el, false));

        if (!colourType || !subType) return resolve();

        toggleDisplay(detail, true);

        const divShow = [];

        if (subType === "Single") {
            divShow.push("divcontrolposition", "divtilterposition", "divcordlength", "divwandlength", "divcutout");
        } else if (subType === "2 on 1 Left-Left") {
            divShow.push("divfirstblind", "divfirstend", "divsecondblind", "divsecondend", "divcordlength", "divwandlength", "divwidthb", "divdropb", "divcordlengthb", "divcutout", "divcutoutb");
        } else if (subType === "2 on 1 Right-Right") {
            divShow.push("divfirstblind", "divfirstend", "divsecondblind", "divsecondend", "divcordlength", "divwidthb", "divdropb", "divcordlengthb", "divwandlengthb", "divcutout", "divcutoutb");
        } else if (subType === "2 on 1 Left-Right") {
            divShow.push("divfirstblind", "divfirstend", "divsecondblind", "divsecondend", "divcordlength", "divwandlength", "divwidthb", "divdropb", "divcordlengthb", "divwandlengthb", "divcutout", "divcutoutb");
        }

        divShow.forEach(id => {
            const el = document.getElementById(id);
            toggleDisplay(el, true);
        });

        if (typeof priceAccess !== "undefined" && priceAccess) {
            toggleDisplay(markup, true);
        }
        resolve();
    });
}
function visibleCustomCordWandLength(type, text, number) {
    return new Promise((resolve, reject) => {
        let thisDiv;

        if (type === "CordLength") {
            if (number === "1") {
                thisDiv = document.getElementById("divcordlengthvalue");
            } else if (number === "2") {
                thisDiv = document.getElementById("divcordlengthvalueb");
            }
        } else if (type === "WandLength") {
            if (number === "1") {
                thisDiv = document.getElementById("divwandlengthvalue");
            } else if (number === "2") {
                thisDiv = document.getElementById("divwandlengthvalueb");
            }
        }

        if (thisDiv) {
            thisDiv.style.display = "none";
            if (text === "Custom") {
                thisDiv.style.display = "";
            }
            resolve();
        }
    });
}
function visibleCutOut(text, number) {
    return new Promise((resolve, reject) => {
        let thisDiv;

        if (number === "1") {
            thisDiv = document.getElementById("divcutoutdetail");
        } else if (number === "2") {
            thisDiv = document.getElementById("divcutoutdetailb");
        }

        if (thisDiv) {
            thisDiv.style.display = "none";
            if (text === "Yes") {
                thisDiv.style.display = "";
            }
            resolve();
        }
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

    const inputs = ["blindtype", "controltype", "colourtype", "qty", "room", "mounting", "subtype", "controlposition", "tilterposition", "width", "drop", "widthb", "dropb", "controllength", "controllengthvalue", "controllengthb", "controllengthvalueb", "wandlength", "wandlengthvalue", "wandlengthb", "wandlengthvalueb", "supply", "cutout", "cuttopleftwidth", "cuttopleftheight", "cuttoprightwidth", "cuttoprightheight", "cutbottomleftwidth", "cutbottomleftheight", "cutbottomrightwidth", "cutbottomrightheight", "cutoutb", "cuttopleftwidthb", "cuttopleftheightb", "cuttoprightwidthb", "cuttoprightheightb", "cutbottomleftwidthb", "cutbottomleftheightb", "cutbottomrightwidthb", "cutbottomrightheightb", "notes", "markup"];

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
    if (!el) return;

    el.innerHTML = "<option value=''></option>";

    list.forEach(item => {
        const opt = document.createElement("option");
        opt.value = item.Value;
        opt.textContent = item.Text;

        if (selected != null && selected == item.Value) {
            opt.selected = true;
        }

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
        mounting: "Mounting",
        subtype: "SubType",
        width: "Width",
        widthb: "WidthB",
        drop: "Drop",
        dropb: "DropB",
        controlposition: "ControlPosition",
        tilterposition: "TilterPosition",
        controllength: "ControlLength",
        controllengthvalue: "ControlLengthValue",
        controllengthb: "ControlLengthB",
        controllengthvalueb: "ControlLengthValueB",
        wandlength: "WandLength",
        wandlengthvalue: "WandLengthValue",
        wandlengthb: "WandLengthB",
        wandlengthvalueb: "WandLengthValueB",
        supply: "Supply",
        notes: "Notes",
        cutout: "CutOut",
        cuttopleftwidth: "CutTopLeftWidth",
        cuttopleftheight: "CutTopLeftHeight",
        cuttoprightwidth: "CutTopRightWidth",
        cuttoprightheight: "CutTopRightHeight",
        cutbottomleftwidth: "CutBottomLeftWidth",
        cutbottomleftheight: "CutBottomLeftHeight",
        cutbottomrightwidth: "CutBottomRightWidth",
        cutbottomrightheight: "CutBottomRightHeight",
        cutoutb: "CutOutB",
        cuttopleftwidthb: "CutTopLeftWidthB",
        cuttopleftheightb: "CutTopLeftHeightB",
        cuttoprightwidthb: "CutTopRightWidthB",
        cuttoprightheightb: "CutTopRightHeightB",
        cutbottomleftwidthb: "CutBottomLeftWidthB",
        cutbottomleftheightb: "CutBottomLeftHeightB",
        cutbottomrightwidthb: "CutBottomRightWidthB",
        cutbottomrightheightb: "CutBottomRightHeightB",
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

    const fields = ["blindtype", "controltype", "colourtype", "qty", "room", "mounting", "subtype", "controlposition", "tilterposition", "width", "drop", "widthb", "dropb", "controllength", "wandlength", "controllengthb", "wandlengthb", "controllengthvalue", "wandlengthvalue", "controllengthvalueb", "wandlengthvalueb", "supply", "notes", "cutout", "cuttopleftwidth", "cuttopleftheight", "cuttoprightwidth", "cuttoprightheight", "cutbottomleftwidth", "cutbottomleftheight", "cutbottomrightwidth", "cutbottomrightheight", "cutoutb", "cuttopleftwidthb", "cuttopleftheightb", "cuttoprightwidthb", "cuttoprightheightb", "cutbottomleftwidthb", "cutbottomleftheightb", "cutbottomrightwidthb", "cutbottomrightheightb", "markup"];

    const formData = {
        headerid: headerId,
        orderid: orderId,
        itemaction: itemAction,
        itemid: itemId,
        designid: designId,
        loginid: loginId,
        rolename: roleAccess,
        customerid: customerId,
        companyid: companyId,
        companydetailid: companyDetailId
    };

    fields.forEach(id => { formData[id] = document.getElementById(id).value; });

    $.ajax({
        type: "POST",
        url: "/Order/Method.aspx/AluminiumProcess",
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
function otomatisDrop(subType, number, drop) {
    return new Promise((resolve) => {
        if (!subType || !number) return resolve();

        if (subType === "2 on 1 Left-Left" || subType === "2 on 1 Left-Right" || subType === "2 on 1 Right-Right") {
            let elementId = null;
            if (number === "1") {
                elementId = "dropb";
            } else if (number === "2") {
                elementId = "drop";
            }

            if (elementId) {
                const el = document.getElementById(elementId);
                if (el) {
                    el.value = drop;
                }
            }
        }
        resolve();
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
    else if (type === "Second Drop") {
        info = "<b>Drop Information</b>";
        info += "<br /><br />";
        info += "The second drop automatically matches and follows the first drop.";
        info += "<br />";
        info += "If the second drop is changed, the first drop will automatically adjust to match it.";
    } else if (type === "Wand Length") {
        info = "<b>Wand Length Information</b>";
        info += "<br /><br />";
        info += "- Standard";
        info += "<br />";
        info += "Our standard wand length is 2/3 from your drop.";
        info += "<br /><br />";
        info += "- Custom";
        info += "<br />";
        info += "Minimum custom wand length is 450mm.";
    } else if (type === "First") {
        let urlImage = "https://ordersblindonline.com/Assets/images/products/aluminium/2on1aluminiumleft-1.png";

        const subType = document.getElementById("subtype").value;
        if (subType === "2 on 1 Left-Left") {
            urlImage = "https://ordersblindonline.com/Assets/images/products/aluminium/2on1aluminiumleft-1.png";
        } else if (subType === "2 on 1 Right-Right") {
            urlImage = "https://ordersblindonline.com/Assets/images/products/aluminium/2on1aluminiumright-1.png";
        } else if (subType === "2 on 1 Left-Right") {
            urlImage = "https://ordersblindonline.com/Assets/images/products/aluminium/2on1aluminiumleftright-1.png";
        }

        info = "<b>Layout Information</b>";
        info += "<br /><br />";
        info += `<img src="${urlImage}" alt="Sub Type Image" style="max-width:100%;height:auto;">`;
        info += "<br /><br />";
    } else if (type === "Second") {
        let urlImage = "https://ordersblindonline.com/Assets/images/products/aluminium/2on1aluminiumleft-1.png";

        const subType = document.getElementById("subtype").value;
        if (subType === "2 on 1 Left-Left") {
            urlImage = "https://ordersblindonline.com/Assets/images/products/aluminium/2on1aluminiumleft-2.png";
        } else if (subType === "2 on 1 Right-Right") {
            urlImage = "https://ordersblindonline.com/Assets/images/products/aluminium/2on1aluminiumright-2.png";
        } else if (subType === "2 on 1 Left-Right") {
            urlImage = "https://ordersblindonline.com/Assets/images/products/aluminium/2on1aluminiumleftright-2.png";
        }

        info = "<b>Layout Information</b>";
        info += "<br /><br />";
        info += `<img src="${urlImage}" alt="Sub Type Image" style="max-width:100%;height:auto;">`;
        info += "<br /><br />";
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
    bindControlType($(this).val());
    bindMounting($(this).val());
});
$("#controltype").on("change", function () {
    const blindtype = document.getElementById("blindtype").value;

    bindColourType(blindtype, $(this).val());
});

$("#colourtype").on("change", function () {
    const blindtype = document.getElementById("blindtype").value;
    bindSubType(blindtype, $(this).val());
});
$("#subtype").on("change", function () {
    const colourtype = document.getElementById("colourtype").value;
    const drop = parseFloat(document.getElementById("drop").value) || 0;

    visiblePageDetail(colourtype, $(this).val());

    otomatisDrop($(this).val(), "1", drop);

    document.getElementById("controllength").value = "";
    document.getElementById("controllengthb").value = "";
    document.getElementById("controllengthvalue").value = "";
    document.getElementById("controllengthvalueb").value = "";

    document.getElementById("wandlength").value = "";
    document.getElementById("wandlengthb").value = "";
    document.getElementById("wandlengthvalue").value = "";
    document.getElementById("wandlengthvalueb").value = "";

    document.getElementById("cutout").value = "";
    document.getElementById("cutoutb").value = "";
});
$("#drop").on("input", function () {
    const subtype = document.getElementById("subtype").value;
    otomatisDrop(subtype, "1", $(this).val());
});
$("#dropb").on("input", function () {
    const subtype = document.getElementById("subtype").value;
    otomatisDrop(subtype, "2", $(this).val());
});
$("#controllength").on("change", function () {
    visibleCustomCordWandLength("CordLength", $(this).val(), "1");
});
$("#controllengthb").on("change", function () {
    visibleCustomCordWandLength("CordLength", $(this).val(), "2");
});
$("#wandlength").on("change", function () {
    visibleCustomCordWandLength("WandLength", $(this).val(), "1");
});
$("#wandlengthb").on("change", function () {
    visibleCustomCordWandLength("WandLength", $(this).val(), "2");
});
$("#cutout").on("change", function () {
    visibleCutOut($(this).val(), "1");
});
$("#cutoutb").on("change", function () {
    visibleCutOut($(this).val(), "2");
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
document.getElementById("modalLayout").addEventListener("hide.bs.modal", function () {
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