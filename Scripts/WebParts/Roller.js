let designIdOri = "28";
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

    await Promise.all([
        getOrderHeader(headerId),
        getDesignName(designId),
        getFormAction(itemAction),
        getCompanyOrder(headerId),
        getCompanyDetailOrder(headerId),
        getRoleAccess(loginId),
        getPriceAccess(loginId)
    ]);

    if (itemAction === "create") {
        visiblePageDetail("", "");
        controlForm(false);
        bindBlindType(designId);
        bindFabricType(designId);
        bindBottomType(designId);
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
            url: "/Order/Method.aspx/PartDetail",
            data: JSON.stringify({ itemId, companyDetailId, orderStatus, roleAccess, action }),
            contentType: "application/json; charset=utf-8",
            dataType: "json"
        });

        const data = response.d;

        fillSelect("#blindtype", data.BlindTypes);
        fillSelect("#colourtype", data.ColourTypes);
        fillSelect("#fabrictype", data.Fabrics);
        fillSelect("#fabriccolour", data.FabricColours);
        fillSelect("#bottomtype", data.Bottoms);
        fillSelect("#bottomcolour", data.BottomColours);

        setFormValues(data.ItemData);

        document.getElementById("divloader").style.display = "none";
        document.getElementById("divorder").style.display = "";

        visiblePageDetail(data.ItemData.BlindType, data.ItemData.ProductId);
        teksBottomColour(data.ItemData.BottomId);
        visibleFlatBottom(data.ItemData.BottomId);
    } catch (error) {
        document.getElementById("divloader").style.display = "none";
    }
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
function getProductName(colourType) {
    if (!colourType) return;

    const type = "ProductName";
    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: colourType }),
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
function getBottomName(bottomType) {
    if (!bottomType) return Promise.resolve("");

    const type = "BottomName";
    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: bottomType }),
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
function getChainLength(chainColour) {
    const type = "ChainLength";

    if (!chainColour) {
        return Promise.resolve(null);
    }

    return new Promise((resolve, reject) => {
        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/StringData",
            data: JSON.stringify({ type: type, dataId: chainColour }),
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

    const pageActionMap = { create: "Add Item", edit: "Edit Item", view: "View Item", copy: "Copy Item" };

    if (pageAction) {
        pageAction.innerText = pageActionMap[itemAction] || "";
    }
    if (submitButton) {
        submitButton.innerText = getSubmitButtonText(itemAction);
    }
}
function getSubmitButtonText(itemAction) {
    const actionMap = { create: "Save Item", edit: "Update Item", view: "Update Item", copy: "Save Item (Copy)" };
    return actionMap[itemAction] || "Submit";
}

function bindBlindType(designType) {
    return new Promise((resolve, reject) => {
        const blindtype = document.getElementById("blindtype");
        blindtype.innerHTML = "";

        if (!designType) {
            const selectedValue = blindtype.value || "";
            Promise.all([
                bindColourType(selectedValue)
            ]).then(resolve).catch(reject);
            return;
        }

        const listData = { type: "BlindType", companydetailid: companyDetailId, designtype: designType, orderstatus: orderStatus, rolename: roleAccess, action: itemAction };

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
                        bindColourType(selectedValue)
                    ]).then(resolve).catch(reject);
                } else {
                    const selectedValue = blindtype.value || "";
                    Promise.all([
                        bindColourType(selectedValue)
                    ]).then(resolve).catch(reject);
                }
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindColourType(blindtype) {
    return new Promise((resolve, reject) => {
        const colourtype = document.getElementById("colourtype");
        colourtype.innerHTML = "";

        if (!blindtype) {
            const selectedValue = colourtype.value || "";
            Promise.all([
                visiblePageDetail(blindtype, selectedValue)
            ]).then(resolve).catch(reject);

            return;
        }

        const listData = { type: "ProductName", blindtype: blindtype, companydetailid: companyDetailId, tubetype: "9", controltype: "17", orderstatus: orderStatus, rolename: roleAccess, action: itemAction };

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
                        visiblePageDetail(blindtype, selectedValue)
                    ]).then(resolve).catch(reject);
                } else {
                    const selectedValue = colourtype.value || "";
                    Promise.all([
                        visiblePageDetail(blindtype, selectedValue)
                    ]).then(resolve).catch(reject);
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

        const listData = { type: "FabricTypeByDesign", designtype: designType, companydetailid: companyDetailId, orderstatus: orderStatus, rolename: roleAccess, action: itemAction };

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
function bindFabricColour(fabricType) {
    return new Promise((resolve, reject) => {
        const fabriccolour = document.getElementById("fabriccolour");
        fabriccolour.innerHTML = "";

        if (!fabricType) {
            resolve();
            return;
        }

        const listData = { type: "FabricColour", fabrictype: fabricType, companydetailid: companyDetailId, orderstatus: orderStatus, rolename: roleAccess, action: itemAction };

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

        const listData = { type: "FabricTypeByDesign", designtype: designType, companydetailid: companyDetailId, orderstatus: orderStatus, rolename: roleAccess, action: itemAction };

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
function bindChainStopper(chainColour) {
    return new Promise((resolve, reject) => {
        const chainstopper = document.getElementById("chainstopper");
        chainstopper.innerHTML = "";

        if (!chainColour) {
            resolve();
            return;
        }

        const listData = { type: "ChainStopper", chaincolour: chainColour, orderstatus: orderStatus, rolename: roleAccess, action: itemAction };

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    chainstopper.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        chainstopper.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        chainstopper.add(option);
                    });

                    if (response.d.length === 1) {
                        chainstopper.selectedIndex = 0;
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
function bindBottomType(designType) {
    return new Promise((resolve, reject) => {
        const bottomtype = document.getElementById("bottomtype");
        bottomtype.innerHTML = "";

        if (!designType) {
            const selectedValue = bottomtype.value || "";
            Promise.resolve(
                bindBottomColour(selectedValue),
                visibleFlatBottom(selectedValue)
            ).then(resolve).catch(reject);
            return;
        }

        const listData = { type: "BottomType", designtype: designType, companydetailid: companyDetailId, orderstatus: orderStatus, rolename: roleAccess, action: itemAction };

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    bottomtype.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        bottomtype.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        bottomtype.add(option);
                    });

                    if (response.d.length === 1) {
                        bottomtype.selectedIndex = 0;
                    }

                    const selectedValue = bottomtype.value || "";
                    Promise.resolve(
                        bindBottomColour(selectedValue),
                        visibleFlatBottom(selectedValue)
                    ).then(resolve).catch(reject);
                } else {
                    const selectedValue = bottomtype.value || "";
                    Promise.resolve(
                        bindBottomColour(selectedValue),
                        visibleFlatBottom(selectedValue)
                    ).then(resolve).catch(reject);
                }
            },
            error: function (error) {
                reject(error);
            }
        });
    });
}
function bindBottomColour(bottomType) {
    return new Promise((resolve, reject) => {
        const bottomcolour = document.getElementById("bottomcolour");
        bottomcolour.innerHTML = "";

        if (!bottomType) {
            resolve();
            return;
        }

        let listData = { type: "BottomColour", bottomtype: bottomType, orderstatus: orderStatus, rolename: roleAccess, action: itemAction };

        $.ajax({
            type: "POST",
            url: "/Order/Method.aspx/ListData",
            data: JSON.stringify({ data: listData }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (Array.isArray(response.d)) {
                    bottomcolour.innerHTML = "";

                    if (response.d.length > 1) {
                        const defaultOption = document.createElement("option");
                        defaultOption.text = "";
                        defaultOption.value = "";
                        bottomcolour.add(defaultOption);
                    }

                    response.d.forEach(function (item) {
                        const option = document.createElement("option");
                        option.value = item.Value;
                        option.text = item.Text;
                        bottomcolour.add(option);
                    });

                    if (response.d.length === 1) {
                        bottomcolour.selectedIndex = 0;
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

function visiblePageDetail(blindType, colourType) {
    return new Promise((resolve, reject) => {
        const detail = document.getElementById("divdetail");
        const markup = document.getElementById("divmarkup");

        const divsToHide = ["divfabric", "divparttube", "divbottomrail", "divbottomposition", "divwidth", "divdrop", "divchain", "divcontrollengthvalue", "divcontrollengthvalue2"].map(id => document.getElementById(id));

        const toggleDisplay = (el, show) => {
            if (el) el.style.display = show ? "" : "none";
        };

        toggleDisplay(detail, false);
        toggleDisplay(markup, false);

        divsToHide.forEach(el => toggleDisplay(el, false));

        if (!blindType || !colourType) {
            return resolve();
        }

        toggleDisplay(detail, true);

        Promise.all([
            getBlindName(blindType),
            getProductName(colourType)
        ]).then(([blindName, productName]) => {
            const divShow = [];

            if (blindName === "Bottom Rail") {
                divShow.push("divwidth");
            } else if (blindName === "Skin Only") {
                divShow.push("divfabric", "divwidth", "divdrop");
                if (productName === "Skin Only + Tube") {
                    divShow.push("divparttube");
                }
                if (productName === "Skin Only + Tube + Bottom Rail") {
                    divShow.push("divparttube", "divbottomrail");
                }
                if (productName === "Skin Only + Bottom Rail") {
                    divShow.push("divbottomrail");
                }
            } else if (blindName === "Chain") {
                divShow.push("divchain");
            }

            divShow.forEach(id => toggleDisplay(document.getElementById(id), true));

            if (typeof priceAccess !== "undefined" && priceAccess) {
                toggleDisplay(markup, true);
            }

            resolve();
        }).catch(error => {
            resolve();
        });
    });
}
function visibleChainLength(chainColour, controlLength, number) {
    return new Promise((resolve) => {
        let thisDiv = null;
        let thisDiv2 = null;

        if (number === 1) {
            thisDiv = document.getElementById("divcontrollengthvalue");
            thisDiv2 = document.getElementById("divcontrollengthvalue2");
        } else if (number === 2) {
            thisDiv = document.getElementById("divcontrollengthvalueb");
            thisDiv2 = document.getElementById("divcontrollengthvalueb2");
        } else if (number === 3) {
            thisDiv = document.getElementById("divcontrollengthvaluec");
            thisDiv2 = document.getElementById("divcontrollengthvaluec2");
        } else if (number === 4) {
            thisDiv = document.getElementById("divcontrollengthvalued");
            thisDiv2 = document.getElementById("divcontrollengthvalued2");
        } else if (number === 5) {
            thisDiv = document.getElementById("divcontrollengthvaluee");
            thisDiv2 = document.getElementById("divcontrollengthvaluee2");
        } else if (number === 6) {
            thisDiv = document.getElementById("divcontrollengthvaluef");
            thisDiv2 = document.getElementById("divcontrollengthvaluef2");
        }

        if (!thisDiv || !thisDiv2) {
            return resolve();
        }

        thisDiv.style.display = "none";
        thisDiv2.style.display = "none";

        getChainLength(chainColour).then(chainLength => {
            if (chainLength === "Static") {
                thisDiv.style.display = "none";
                thisDiv2.style.display = "";
            } else if (chainLength === "Flexible") {
                thisDiv.style.display = "";
                thisDiv2.style.display = "none";
            } else {
                thisDiv.style.display = "";
                thisDiv2.style.display = "";
            }

            resolve();

        }).catch(error => {
            resolve();
        });
    });
}
function visibleFlatBottom(bottomType) {
    return new Promise((resolve, reject) => {
        let thisDiv = document.getElementById("divbottomoption");

        if (!thisDiv) {
            reject();
            return;
        }

        thisDiv.style.display = "none";

        getBottomName(bottomType).then(bottomName => {
            if (bottomName === "Flat") {
                thisDiv.style.display = "";
            }
            resolve();
        }).catch(error => {
            resolve();
        });
    });
}

function loaderPage(itemAction) {
    return new Promise((resolve) => {
        if (itemAction === "create") {
            document.getElementById("divloader").style.display = "none";
            document.getElementById("divorder").style.display = "";
        }
        resolve();
    });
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

    const inputs = ["blindtype", "colourtype", "qty", "fabrictype", "fabriccolour", "parttube", "bottomtype", "bottomcolour", "bottomoption", "width", "drop", "notes", "markup"];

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
function setFormValues(itemData) {
    const mapping = {
        blindtype: "BlindType",
        colourtype: "ProductId",
        qty: "Qty",
        fabrictype: "FabricId",
        fabriccolour: "FabricColourId",
        parttube: "PartTube",
        bottomtype: "BottomId",
        bottomcolour: "BottomColourId",
        bottomoption: "FlatOption",
        width: "Width",
        drop: "Drop",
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
        const resetFields = ["notes"];
        resetFields.forEach(id => {
            const el = document.getElementById(id);
            if (el) el.value = "";
        });
    }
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
function submitProcess() {
    toggleButtonState(true, "Processing...");

    const fields = ["blindtype", "colourtype", "qty", "fabrictype", "fabriccolour", "parttube", "bottomtype", "bottomcolour", "bottomoption", "width", "drop", "notes", "markup"];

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
        url: "/Order/Method.aspx/RollerPartProcess",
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
function redirectOrder() {
    window.location.replace("/order");
}
function updateLinkDetail(myId) {
    const link = document.getElementById("orderDetail");
    if (!link || !headerId) return;

    link.href = `/order/detail?orderid=${myId}`;
}
function teksBottomColour(bottomType) {
    return new Promise((resolve) => {
        let lblBottomColour = document.getElementById("lblbottomcolour");

        if (lblBottomColour) {
            getBottomName(bottomType).then(bottomName => {
                if (bottomName === "Trim") {
                    lblBottomColour.innerText = "Trim Style";
                } else {
                    lblBottomColour.innerText = "Bottom Colour";
                }
            }).catch(error => { resolve(); });
        }

        resolve();
    });
}

$("#blindtype").on("change", function () {
    bindColourType($(this).val());
});
$("#colourtype").on("change", function () {
    const blindtype = document.getElementById("blindtype").value;
    visiblePageDetail(blindtype, $(this).val());
});
$("#fabrictype").on("change", function () {
    bindFabricColour($(this).val());
});
$("#chaincolour").on("change", function () {
    const chainColour = $(this).val();
    if (!chainColour) {
        $("#controllength").val("");
    }
    const controllength = $("#controllength").val();
    bindChainStopper(chainColour);
    visibleCustomChainLength(chainColour, controllength, 1);
});
$("#bottomtype").on("change", function () {
    bindBottomColour($(this).val());

    teksBottomColour($(this).val());
    visibleFlatBottom($(this).val());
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
document.addEventListener("keydown", function (e) {
    if (e.key === "F10") {
        e.preventDefault();
        document.getElementById("submit").click();
    }
});