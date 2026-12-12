
// Global utility functions
function gpAlert(message, type) {
    alert(message);
}

// ── Navbar command search ─────────────────────────────────────────────────────
// A Syncfusion-styled search bar that indexes the rendered (permission-filtered)
// navigation. Supports:
//   • Ctrl/⌘ + K to focus from anywhere
//   • Grouped results — Pages (from the menu) and Records (from registered providers)
//   • Recent pages + starred Favorites shown on focus before typing
//
// Record search is pluggable: features can register an async provider via
//   window.AppSearch.registerRecordProvider(async function (query) {
//       return [{ title: 'Customer: ABC Ltd', tag: 'Party Master', url: '/Party/Edit/5', icon: 'bi-person' }];
//   });
// Until a provider is registered the Records group simply doesn't appear.
window.AppSearch = (function () {
    var RECENT_KEY = 'DigisureERP-search-recent';
    var FAV_KEY    = 'DigisureERP-search-fav';
    var recordProviders = [];

    function load(key) { try { return JSON.parse(localStorage.getItem(key) || '[]'); } catch (e) { return []; } }
    function save(key, v) { try { localStorage.setItem(key, JSON.stringify(v)); } catch (e) {} }

    function pushRecent(page) {
        if (!page || !page.url) return;
        var list = load(RECENT_KEY).filter(function (p) { return p.url !== page.url; });
        list.unshift({ label: page.label, url: page.url, crumb: page.crumb || '' });
        save(RECENT_KEY, list.slice(0, 8));
    }

    function getRecent()  { return load(RECENT_KEY); }
    function getFav()     { return load(FAV_KEY); }
    function isFav(url)   { return getFav().some(function (p) { return p.url === url; }); }
    function toggleFav(page) {
        var list = getFav();
        var i = list.findIndex(function (p) { return p.url === page.url; });
        if (i >= 0) list.splice(i, 1);
        else list.unshift({ label: page.label, url: page.url, crumb: page.crumb || '' });
        save(FAV_KEY, list);
    }

    return {
        registerRecordProvider: function (fn) { if (typeof fn === 'function') recordProviders.push(fn); },
        _providers: function () { return recordProviders; },
        pushRecent: pushRecent, getRecent: getRecent,
        getFav: getFav, isFav: isFav, toggleFav: toggleFav
    };
}());

(function () {
    function init() {
        var host    = document.getElementById('menuSearch');
        var results = document.getElementById('menuSearchResults');
        var navRoot = document.getElementById('navbar-menu');
        if (!host || !results || !navRoot) return;

        function clean(s) { return (s || '').replace(/\s+/g, ' ').trim(); }
        function esc(s) {
            return (s || '').replace(/[&<>"']/g, function (c) {
                return { '&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;' }[c];
            });
        }
        function lastCrumb(c) { var p = (c || '').split('›'); return clean(p[p.length - 1]); }

        // 1. Build the page index from the rendered menu.
        var pages = [];
        navRoot.querySelectorAll('a[href]').forEach(function (a) {
            var href = a.getAttribute('href');
            if (!href || href === '#') return;
            var label = clean(a.textContent);
            if (!label) return;
            var crumbs = [];
            var sub = a.closest('.dropdown-submenu');
            if (sub) { var st = sub.querySelector(':scope > a'); if (st) crumbs.push(clean(st.textContent)); }
            var top = a.closest('.nav-item.dropdown');
            if (top) { var tt = top.querySelector(':scope > a .nav-link-title'); if (tt) crumbs.unshift(clean(tt.textContent)); }
            var ic = a.querySelector('i.bi');
            pages.push({ label: label, url: href, crumb: crumbs.join(' › '),
                         icon: ic ? ic.className.replace(/\s*me-2\s*/, ' ').trim() : 'bi bi-window' });
        });

        // 2. Record the current page as "recent".
        try {
            var here = pages.find(function (p) {
                try { return new URL(p.url, location.origin).pathname.toLowerCase() === location.pathname.toLowerCase(); }
                catch (e) { return false; }
            });
            if (here) window.AppSearch.pushRecent(here);
        } catch (e) {}

        // 3. Syncfusion TextBox.
        var tb;
        try {
            tb = new ej.inputs.TextBox({ placeholder: 'Search…', cssClass: 'ms-input' });
            tb.appendTo(host);
            tb.addIcon('prepend', 'e-icons e-search ms-search-icon');
        } catch (e) { tb = null; }
        var input = tb ? tb.element : host;   // graceful fallback to the raw input

        // 4. State + rendering.
        var current = [];   // flat list of actionable rows, in display order
        var active  = -1;
        var lastQuery = '';

        function pageItem(p) {
            return { type: 'page', label: p.label, url: p.url, crumb: p.crumb,
                     tag: lastCrumb(p.crumb), icon: p.icon, fav: window.AppSearch.isFav(p.url) };
        }

        function sectionsFor(q) {
            var out = [];
            if (!q) {
                var rec = window.AppSearch.getRecent().slice(0, 3);
                if (rec.length) out.push({ title: 'Recent', icon: 'bi-clock-history', items: rec.map(pageItem) });
                var fav = window.AppSearch.getFav();
                if (fav.length) out.push({ title: 'Favorites', icon: 'bi-star-fill', items: fav.map(pageItem) });
                return out;
            }
            var hits = pages.filter(function (p) {
                return p.label.toLowerCase().indexOf(q) !== -1 || p.crumb.toLowerCase().indexOf(q) !== -1;
            }).slice(0, 8).map(pageItem);
            if (hits.length) out.push({ title: 'Pages', icon: 'bi-window-stack', items: hits });
            return out;
        }

        function render(sections, q) {
            current = [];
            if (!sections.length) {
                results.innerHTML = '<div class="ms-empty">' +
                    (q ? 'No matching pages or records' : 'Type to search pages and records…') + '</div>';
                results.classList.add('show');
                return;
            }
            var html = '';
            sections.forEach(function (sec) {
                html += '<div class="ms-section">' +
                        '<div class="ms-section-head"><i class="bi ' + sec.icon + '"></i>' + esc(sec.title) +
                        '</div>';
                sec.items.forEach(function (it) {
                    var i = current.length; current.push(it);
                    var star = it.type === 'page'
                        ? '<button class="ms-star' + (it.fav ? ' on' : '') + '" data-star="' + i +
                          '" title="' + (it.fav ? 'Remove favorite' : 'Add favorite') +
                          '"><i class="bi ' + (it.fav ? 'bi-star-fill' : 'bi-star') + '"></i></button>'
                        : '';
                    var icon = it.type === 'record' ? (it.icon || 'bi bi-card-list') : it.icon;
                    if (icon.indexOf('bi-') === icon.indexOf(icon) && icon.indexOf('bi ') === -1) icon = 'bi ' + icon;
                    html += '<a href="' + esc(it.url) + '" class="ms-item' + (i === active ? ' active' : '') +
                            '" data-i="' + i + '">' +
                            '<span class="ms-item-icon ms-' + it.type + '"><i class="' + icon + '"></i></span>' +
                            '<span class="ms-item-body"><span class="ms-item-title">' + esc(it.label) + '</span></span>' +
                            (it.tag ? '<span class="ms-item-tag">' + esc(it.tag) + '</span>' : '') +
                            star + '</a>';
                });
                html += '</div>';
            });
            results.innerHTML = html;
            results.classList.add('show');
        }

        function rerender() {
            var q = lastQuery;
            render(sectionsFor(q), q);
            if (q) appendRecords(q);
        }

        // Async record providers — appended after pages without blocking.
        function appendRecords(q) {
            var providers = window.AppSearch._providers();
            if (!providers.length) return;
            Promise.all(providers.map(function (fn) {
                try { return Promise.resolve(fn(q)).catch(function () { return []; }); }
                catch (e) { return Promise.resolve([]); }
            })).then(function (lists) {
                if (lastQuery !== q) return;   // user kept typing
                var recs = [].concat.apply([], lists).slice(0, 8).map(function (r) {
                    return { type: 'record', label: r.title, url: r.url, tag: r.tag || '', icon: r.icon || 'bi-card-list' };
                });
                if (!recs.length) return;
                var sections = sectionsFor(q);
                sections.push({ title: 'Records', icon: 'bi-database', items: recs });
                render(sections, q);
            });
        }

        function open()  { lastQuery = input.value.trim().toLowerCase(); active = lastQuery ? 0 : -1; rerender(); }
        function close() { results.classList.remove('show'); }
        function go(i)   { if (i >= 0 && i < current.length) location.href = current[i].url; }

        input.addEventListener('input', function () {
            lastQuery = input.value.trim().toLowerCase();
            active = lastQuery ? 0 : -1;
            render(sectionsFor(lastQuery), lastQuery);
            if (lastQuery) appendRecords(lastQuery);
        });
        input.addEventListener('focus', open);
        input.addEventListener('keydown', function (e) {
            if (e.key === 'Escape') { close(); input.blur(); return; }
            if (!current.length) return;
            if (e.key === 'ArrowDown') { e.preventDefault(); active = (active + 1) % current.length; rerender(); }
            else if (e.key === 'ArrowUp') { e.preventDefault(); active = (active - 1 + current.length) % current.length; rerender(); }
            else if (e.key === 'Enter') { e.preventDefault(); go(active); }
        });

        results.addEventListener('mousedown', function (e) {
            var star = e.target.closest('.ms-star');
            if (star) {
                e.preventDefault(); e.stopPropagation();
                var it = current[parseInt(star.getAttribute('data-star'), 10)];
                if (it) { window.AppSearch.toggleFav(it); rerender(); }
                return;
            }
            var item = e.target.closest('.ms-item');
            if (item) { e.preventDefault(); go(parseInt(item.getAttribute('data-i'), 10)); }
        });

        document.addEventListener('click', function (e) {
            if (!e.target.closest('.menu-search')) close();
        });

        // Ctrl/⌘ + K from anywhere.
        document.addEventListener('keydown', function (e) {
            if ((e.ctrlKey || e.metaKey) && (e.key === 'k' || e.key === 'K')) {
                e.preventDefault();
                input.focus();
                if (input.select) input.select();
            }
        });
    }

    if (document.readyState !== 'loading') init();
    else document.addEventListener('DOMContentLoaded', init);
}());



// ======== Common Function Dated 14 July 2026 : YOGRAJ VERMA ============= Start

// ======== Common Lookup Loader ============= Start
function loadLookup(url, ddlSelector, tableName, callback = null) {
    $.ajax({
        url: url,
        type: 'GET',
        success: function (data) {

            var ddl = $(ddlSelector);
            ddl.empty();
            ddl.append(`<option value="">-- Select ${tableName} --</option>`);

            $.each(data, function (_, item) {
                ddl.append(
                    `<option value="${item.id}">${item.name}</option>`
                );
            });

            // Optional callback if data needs to be stored
            if (typeof callback === "function") {
                callback(data);
            }
        },
        error: function (xhr) {
            console.log(xhr);
            alert(`Unable to load ${tableName} list.`);
        }
    });
}
// ======== Common Lookup Loader ============= END
function setValue(id, value) {
    // console.log(id);
    //console.log(value);
    const el = document.getElementById(id);

    if (!el) {
        console.error('Missing control:', id);
        return;
    }
    el.value = value ?? '';
}
function setChecked(id, value) {
    const el = document.getElementById(id);

    if (!el) {
        console.warn(`Checkbox not found: ${id}`);
        return;
    }

    el.checked = !!value;
}
function setDateValue(id, value) {
    const el = document.getElementById(id);

    if (!el) {
        console.error('Missing control:', id);
        return;
    }

    el.value = value ? value.substring(0, 10) : null;
    el.value = value ?? '';
}
// ======== Common Function Dated 14 July 2026 : YOGRAJ VERMA ============= END


// ======== Common Function Dated 14 July 2026 : AKASH CHAURASIA ============= Start
function createLookupCombo(selector, source, tableName, options = {}) {

    var dropdown = new ej.dropdowns.DropDownList({
        placeholder: options.placeholder || `Select ${tableName}`,
        popupHeight: options.popupHeight || "250px",
        allowFiltering: true,
        filterType: 'Contains',
        fields: {
            text: options.textField || "Name",
            value: options.valueField || "Id"
        },

        change: function (args) {
            if (typeof options.change === "function") {
                options.change(args);
            }
        }
    });

    // Static Array Data
    if (Array.isArray(source)) {

        dropdown.dataSource = source;

        dropdown.appendTo(selector);

        return dropdown;
    }

    // Append dropdown first
    dropdown.appendTo(selector);

    // API Data
    $.ajax({
        url: source,
        type: "GET",

        success: function (data) {

            var list = data.result || data;

            // Optional: Display "Code - Name"
            if (options.concatFields) {

                list = list.map(function (item) {

                    item.displayText =
                        item[options.valueField] + " - " +
                        item[options.textField];

                    return item;
                });

                dropdown.fields = {
                    text: "displayText",
                    value: options.valueField
                };
            }

            dropdown.dataSource = list;
            dropdown.dataBind();

            if (typeof options.callback === "function") {
                options.callback(list);
            }
        },

        error: function () {
            alert(`Unable to load ${tableName} list.`);
        }
    });

    return dropdown;
}
function lookupValueAccessor(dataSource, valueField, textField) {
    return function (field, data) {
        var item = dataSource.find(x => x[valueField] == data[field]); 
        return item ? `${item[valueField]}-${item[textField]}` : '';
    };
}
function clearForm() {
    document.querySelectorAll('input.form-control:not(.erp-fy-readonly)').forEach(function (i) { i.value = ''; });
    document.querySelectorAll('input.form-check-input[type="checkbox"]').forEach(function (i) { i.checked = false; });
    document.querySelectorAll('textarea.form-control').forEach(function (i) {
        i.value = '';
    });

    document.querySelectorAll('.sync-clear').forEach(function (el) {
        var instance =
            ej.base.getComponent(el, 'combobox') ||
            ej.base.getComponent(el, 'dropdownlist');

        if (instance) {
            instance.value = null;
        }
    });
}
// ======== Common Function Dated 14 July 2026 : AKASH CHAURASIA ============= END

// ======== Common Function Dated 16 July 2026 : NITESH SRIVASTAVA ============= Start
function setError(controlId, errorId, message) {
    
    $('#' + controlId).addClass('is-invalid');
    $('#' + errorId).text(message)
        .css('display', 'block')        ;
}

function nullIfEmpty(value) {
    if (value == null) return null;

    value = value.toString().trim();

    return value === '' ? null : value;
}
function formatDateForInput(date) {
    if (!date) return '';
    return date.split('T')[0];
}
function escapeHtml(value) {
    return String(value ?? '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#039;');
}
// ======== Common Function Dated 16 July 2026 : NITESH SRIVASTAVA ============= END