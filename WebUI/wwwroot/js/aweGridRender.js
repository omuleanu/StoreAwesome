var aweGridRender = function ($) {
    const prodUrl = (item, k, page) => {
        let qs = new URLSearchParams();

        if (k) qs.append('k', k);
        if (page > 1) qs.append('page', page);

        const queryString = qs.toString();
        return `/${item?.UrlName}/prod/${item?.Id}${queryString ? '?' + queryString : ''}`;
    };

    const prodPrice = (item) => `
    <div class="a-price">
        <span class="a-price-symbol">$</span>
        <span class="a-price-whole">${item.Pricew}</span>
        <span class="a-price-fraction">${item.Pricef}</span>
    </div>`;


    return {
        productItem: function (o) {
            var api = o.api;

            api.renderItem = function ({ attr, item }) {
                var page = site.resPage;
                var keyword = site.resKeyword;

                let content = `
    <a class="prodImga" href="${prodUrl(item, keyword, page)}">
        ${item.Picture ? `<img src="/pictures/Products/${item.Picture}" alt="${item.Name}" />` : ""}
    </a>
    <div class="prodDetail">
        <h2 class="prodName">
            <a class="prodLink" href="${prodUrl(item, keyword, page)}">
                ${item.Name}
            </a>
        </h2>
        ${prodPrice(item)}
    </div>`;

                attr.class += ' prodItem';
                return `<div ${awef.objToAttrStr(attr)}>${content}</div>`;
            };

            // ignore columns width for grid content width
            o.syncon = 0;

            // no alt rows
            o.alt = 0;
        },

        cartItem: function (o) {
            var api = o.api;

            api.renderItem = function (opt) {
                const { attr, item } = opt;

                // find column by Bind
                const colByBind = aweUtils.columnByBind;

                // get column value
                function val(col, cls) {
                    return aweUtils.gcvw(api, col, opt, cls);
                }

                let content = '';

                if (item.Removed) {
                    content += `
        <div>
            <span class="crtItmName">${item.Name}</span> has been removed from your cart because it isn't available at this moment.
        </div>`;
                } else if (item.Price) {
                    content += `
        <div class="crtImg">${val(colByBind(o, 'Picture'))}</div>
        <div>
            <p>
                <a class="crtItmName" href="${prodUrl(item)}">${item.Name}</a>
            </p>
            <p class="crtItmSmallPrice"> $${item.Price}</p>
            <div class="crtActions">
                <div>Qty:</div>
                <div>${val(colByBind(o, 'Quantity'))}</div>
                <i class="separator">|</i>
                <button type="button" class="awe-btn crtDel">Delete</button>
            </div>
        </div>
        <div class="crtItmPrice"> $${item.PriceStr}</div>`;

                    attr.class += " cartItem";
                } else {
                    // footer
                    content += item.Total;
                    attr.class += " crtTotal";
                }

                return `<div ${awef.objToAttrStr(attr)}>${content}</div>`;
            };            

            // ignore columns width for grid content width
            o.syncon = 0;

            // no alt rows
            o.alt = 0;
        },

        checkoutItem: function (o) {
            var api = o.api;

            api.renderItem = function (opt) {
                const { attr, item } = opt;

                // get column value
                function val(col, cls) {
                    return aweUtils.gcvw(api, col, opt, cls);
                }

                var colPic = aweUtils.columnByBind(o, 'Picture');
                let content = '';
                if (item.Removed) {
                    content += `
        <div>
            <span class="crtItmName">${item.Name}</span> has been removed from your cart because it isn't available at this moment.
        </div>`;
                } else {
                    content += `
        <div class="crtImg">${val(colPic)}</div>
        <input type="hidden" name="[${opt.rowIndex}].ItemId" value="${item.Id}" />
        <input type="hidden" name="[${opt.rowIndex}].Quantity" value="${item.Quantity}" />
        <input type="hidden" name="[${opt.rowIndex}].Price" value="${item.Price}" />
        <div>
            <p class="crtItmName">${item.Name}</p>
            <p class="crtItmSmallPrice"> $${item.Price}</p>
            Quantity: ${item.Quantity}
        </div>
        <div class="crtItmPrice"> $${item.PriceStr}</div>`;
                    attr.class += " cartItem";
                }

                return `<div ${awef.objToAttrStr(attr)}>${content}</div>`;
            }            

            // ignore columns width for grid content
            o.syncon = 0;
            // no alt rows
            o.alt = 0;
        }
    };
}(jQuery);