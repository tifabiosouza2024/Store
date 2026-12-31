
document.addEventListener('DOMContentLoaded', function () {

    // Pesquisa: preserva os critérios de ordenação
    const searchForm = document.getElementById('operationSearchForm');

    if (searchForm) {
        searchForm.addEventListener('submit', function (event) {
            event.preventDefault();

            const url = new URL(window.location.href);
            const search = document.getElementById('operationSearch').value.trim();

            if (search)
                url.searchParams.set('search', search);
            else
                url.searchParams.delete('search');

            url.searchParams.set('page', '1');

            window.location.href = url.toString();
        });
    }

    // Ordenação mobile
    const criteria = document.getElementById('mobileSortCriteria');
    const template = document.getElementById('mobileSortTemplate');
    const addButton = document.getElementById('addMobileSort');
    const applyButton = document.getElementById('applyMobileSort');

    if (!criteria || !template || !addButton || !applyButton)
        return;

    function updateSortOptions() {
        const selects = [...criteria.querySelectorAll('[data-sort-field]')];

        selects.forEach(select => {
            [...select.options].forEach(option => {
                option.disabled = selects.some(other =>
                    other !== select && other.value === option.value);
            });
        });

        const totalFields = template.content.querySelectorAll('[data-sort-field] option').length;

        addButton.disabled = selects.length >= totalFields;

        criteria.querySelectorAll('[data-remove-sort]').forEach(button => {
            button.disabled = selects.length === 1;
        });
    }

    addButton.addEventListener('click', function () {
        const usedFields = [...criteria.querySelectorAll('[data-sort-field]')]
            .map(select => select.value);

        const availableField = [...template.content.querySelectorAll('[data-sort-field] option')]
            .find(option => !usedFields.includes(option.value));

        if (!availableField)
            return;

        const newRow = template.content.firstElementChild.cloneNode(true);

        newRow.querySelector('[data-sort-field]').value = availableField.value;

        criteria.appendChild(newRow);

        updateSortOptions();
    });

    criteria.addEventListener('click', function (event) {
        const removeButton = event.target.closest('[data-remove-sort]');

        if (!removeButton || criteria.querySelectorAll('[data-sort-row]').length <= 1)
            return;

        removeButton.closest('[data-sort-row]').remove();

        updateSortOptions();
    });

    criteria.addEventListener('change', updateSortOptions);

    applyButton.addEventListener('click', function () {
        const url = new URL(window.location.href);
        const rows = [...criteria.querySelectorAll('[data-sort-row]')];

        [...url.searchParams.keys()]
            .filter(key => key.toLowerCase().startsWith('orderby'))
            .forEach(key => url.searchParams.delete(key));

        rows.forEach(row => {
            const field = row.querySelector('[data-sort-field]').value;
            const direction = row.querySelector('[data-sort-direction]').value;

            url.searchParams.set(`orderBy${field}`, direction);
        });

        url.searchParams.set('page', '1');

        window.location.href = url.toString();
    });

    updateSortOptions();
});