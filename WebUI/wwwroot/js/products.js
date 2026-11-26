$(function () {
    var g = $('#gridProducts');
    g.on('awebeginload', function (e, data) {
        var page = g.data('o').pg;
                
        site.resPage = page;
        setPage(page);
    });
});

function setPage(p) {
    const url = new URL(window.location.href);
    var prms = url.searchParams;

    if (p == 1) {
        var currentPage = prms.get('page');
        if (!currentPage) {
            return;
        }
    }

    prms.set('page', p);
    history.replaceState(null, '', url)
}

function productsDataFunc(url, version) {
    return function (sgp) {        
        return cstorg.getf(url, sgp, null, version)();
    }
}