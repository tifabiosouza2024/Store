document.addEventListener('DOMContentLoaded', function () {

    const search = document.getElementById('Search');
    const clearSearch = document.getElementById('clearSearch');
    const resetSearch = document.getElementById('resetSearch');
    const emptySearch = document.getElementById('EmptySearch');
    const contactCount = document.getElementById('ContactCount');

    const desktopItems = document.querySelectorAll('#ContactTableBody .contact-item');
    const mobileItems = document.querySelectorAll('#ContactCards .contact-item');

    function normalizeText(text) {
        return text
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .toLocaleLowerCase('pt-BR');
    }

    function filterContacts() {

        const term = normalizeText(search.value.trim());

        let visibleCount = 0;

        function filterItems(items, countResults) {

            items.forEach(item => {

                const content = normalizeText(item.dataset.search);
                const visible = content.includes(term);

                item.classList.toggle('d-none', !visible);

                if (visible && countResults)
                    visibleCount++;

            });

        }

        filterItems(desktopItems, true);
        filterItems(mobileItems, false);

        const hasResults = visibleCount > 0;

        emptySearch.classList.toggle(
            'd-none',
            hasResults || !term
        );

        contactCount.textContent =
            `${visibleCount} ${visibleCount === 1 ? 'contato' : 'contatos'}`;

    }

    function clearSearchValue() {

        search.value = '';
        filterContacts();
        search.focus();

    }

    search.addEventListener('input', filterContacts);
    clearSearch.addEventListener('click', clearSearchValue);
    resetSearch?.addEventListener('click', clearSearchValue);

});