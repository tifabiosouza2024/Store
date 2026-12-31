
document.addEventListener('click', function (event) {
    const header = event.target.closest('th[data-field]');

    if (!header)
        return;

    const field = header.dataset.field;
    const parameter = `OrderBy${field}`;

    const params = new URLSearchParams(window.location.search);
    const currentOrder = params.get(parameter);

    let nextOrder;

    switch (currentOrder) {
        case 'asc':
            nextOrder = 'desc';
            break;

        case 'desc':
            nextOrder = null;
            break;

        default:
            nextOrder = 'asc';
            break;
    }

    if (nextOrder)
        params.set(parameter, nextOrder);
    else
        params.delete(parameter);

    params.set('page', '1');

    const url = new URL(window.location.href);
    url.search = params.toString();

    window.history.replaceState(null, '', url);

    header.dataset.order = nextOrder ?? '';
});

// Alteração do período predefinido.
document.getElementById('Period')?.addEventListener('change', function () {
    if (this.value) {
        document.getElementById('StartDate').value = '';
        document.getElementById('EndDate').value = '';
    }
});

// Alteração das datas personalizadas.
['StartDate', 'EndDate'].forEach(id => {
    document.getElementById(id)?.addEventListener('change', function () {
        if (this.value)
            document.getElementById('Period').value = 0;
    });
});

document.getElementById('clearSearch')?.addEventListener('click', function () {
    const search = document.getElementById('Search');

    if (search) {
        search.value = '';
    }
});
// Aplicação dos filtros.
document.getElementById('applyTableChanges')?.addEventListener('click', function () {
    const params = new URLSearchParams(window.location.search);

    const period = document.getElementById('Period')?.value;
    const startDate = document.getElementById('StartDate')?.value;
    const endDate = document.getElementById('EndDate')?.value;
    const userId = document.getElementById('UserId')?.value;
    const search = document.getElementById('Search')?.value;
    const status = document.getElementById('Status')?.value;
    const supplierId = document.getElementById('SupplierId')?.value;

    if (period)
        params.set('Period', period);
    else
        params.delete('Period');

    if (startDate)
        params.set('StartDate', startDate);
    else
        params.delete('StartDate');

    if (endDate)
        params.set('EndDate', endDate);
    else
        params.delete('EndDate');

    if (userId)
        params.set('UserId', userId)
    else
        params.delete('UserId');

    if (search)
        params.set('Search', search)
    else
        params.delete('Search');

    if (status)
        params.set('Status', status)
    else
        params.delete('Status');

    if (supplierId)
        params.set('SupplierId', supplierId)
    else
        params.delete('SupplierId');

    params.set('page', '1');

    const url = new URL(window.location.href);
    url.search = params.toString();

    window.location.href = url.toString();
});
// limpar dos filtros.
document.getElementById('clearFilters')?.addEventListener('click', function () {
    window.location.href = window.location.origin + window.location.pathname;
});
