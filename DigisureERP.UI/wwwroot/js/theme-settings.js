/**
 * DigisureERP Theme Settings
 * Manages the theme customiser panel: color mode, accent color, font,
 * gray-scale base, and border-radius. All selections are persisted to
 * localStorage and applied via CSS custom properties on <html>.
 */
(function () {
    'use strict';

    // ── Constants ────────────────────────────────────────────────────────────
    var LS_KEY = 'DigisureERP-settings';

    var DEFAULTS = {
        theme:  'light',
        color:  'blue',
        font:   'sans-serif',
        base:   'gray',
        radius: 1
    };

    var COLORS = {
        blue:   { hex: '#066fd1', rgb: '6,111,209'   },
        azure:  { hex: '#4299e1', rgb: '66,153,225'  },
        indigo: { hex: '#4263eb', rgb: '66,99,235'   },
        purple: { hex: '#ae3ec9', rgb: '174,62,201'  },
        pink:   { hex: '#d6336c', rgb: '214,51,108'  },
        red:    { hex: '#d63939', rgb: '214,57,57'   },
        orange: { hex: '#f76707', rgb: '247,103,7'   },
        yellow: { hex: '#f59f00', rgb: '245,159,0'   },
        lime:   { hex: '#74b816', rgb: '116,184,22'  },
        green:  { hex: '#2fb344', rgb: '47,179,68'   },
        teal:   { hex: '#0ca678', rgb: '12,166,120'  },
        cyan:   { hex: '#17a2b8', rgb: '23,162,184'  }
    };

    var FONTS = {
        'sans-serif': "Inter, -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif",
        'serif':      "Georgia, Cambria, 'Times New Roman', Times, serif",
        'monospace':  "'Courier New', Courier, 'Lucida Console', monospace",
        'comic':      "'Comic Sans MS', 'Chalkboard SE', cursive"
    };

    // Tailwind-style gray-scale palettes (indices 0-9 = 50,100,200,300,400,500,600,700,800,900)
    var BASES = {
        slate:   ['#f8fafc','#f1f5f9','#e2e8f0','#cbd5e1','#94a3b8','#64748b','#475569','#334155','#1e293b','#0f172a'],
        gray:    ['#f9fafb','#f3f4f6','#e5e7eb','#d1d5db','#9ca3af','#6b7280','#4b5563','#374151','#1f2937','#111827'],
        zinc:    ['#fafafa','#f4f4f5','#e4e4e7','#d4d4d8','#a1a1aa','#71717a','#52525b','#3f3f46','#27272a','#18181b'],
        neutral: ['#fafafa','#f5f5f5','#e5e5e5','#d4d4d4','#a3a3a3','#737373','#525252','#404040','#262626','#171717'],
        stone:   ['#fafaf9','#f5f5f4','#e7e5e4','#d6d3d1','#a8a29e','#78716c','#57534e','#44403c','#292524','#1c1917']
    };

    var RADII = {
        0:   { base: '0',     sm: '0',    lg: '0',     xl: '0',     xxl: '0'    },
        0.5: { base: '2px',   sm: '1px',  lg: '4px',   xl: '6px',   xxl: '8px'  },
        1:   { base: '4px',   sm: '2px',  lg: '8px',   xl: '12px',  xxl: '16px' },
        1.5: { base: '6px',   sm: '4px',  lg: '12px',  xl: '18px',  xxl: '24px' },
        2:   { base: '10px',  sm: '6px',  lg: '18px',  xl: '28px',  xxl: '36px' }
    };

    // ── Storage ───────────────────────────────────────────────────────────────
    function load() {
        try {
            return Object.assign({}, DEFAULTS, JSON.parse(localStorage.getItem(LS_KEY) || '{}'));
        } catch (e) {
            return Object.assign({}, DEFAULTS);
        }
    }

    function save(s) {
        localStorage.setItem(LS_KEY, JSON.stringify(s));
    }

    // ── Apply settings to <html> via CSS vars ─────────────────────────────────
    function apply(s) {
        var root = document.documentElement;

        // 1. Color mode
        root.setAttribute('data-bs-theme', s.theme || 'light');

        // 2. Accent color — set both Tabler and Bootstrap 5 primary vars
        var c = COLORS[s.color] || COLORS.blue;
        root.style.setProperty('--tblr-primary',          c.hex);
        root.style.setProperty('--tblr-primary-rgb',      c.rgb);
        root.style.setProperty('--tblr-primary-lt',       c.hex + '22');
        root.style.setProperty('--tblr-primary-dark',     shadeHex(c.hex, -15));
        root.style.setProperty('--tblr-link-color',       c.hex);
        root.style.setProperty('--tblr-link-hover-color', shadeHex(c.hex, -20));
        root.style.setProperty('--bs-primary',            c.hex);
        root.style.setProperty('--bs-primary-rgb',        c.rgb);
        root.style.setProperty('--bs-link-color',         c.hex);
        root.style.setProperty('--bs-link-hover-color',   shadeHex(c.hex, -20));

        // 3. Font family
        var ff = FONTS[s.font] || FONTS['sans-serif'];
        root.style.setProperty('--tblr-font-sans-serif', ff);
        root.style.setProperty('--bs-font-sans-serif',   ff);
        document.body && (document.body.style.fontFamily = ff);

        // 4. Gray-scale base
        var base = BASES[s.base] || BASES.gray;
        var keys = ['50', '100', '200', '300', '400', '500', '600', '700', '800', '900'];
        base.forEach(function (val, i) {
            root.style.setProperty('--tblr-gray-' + keys[i], val);
        });

        // 5. Border radius
        var r = RADII[s.radius] || RADII[1];
        root.style.setProperty('--tblr-border-radius',       r.base);
        root.style.setProperty('--tblr-border-radius-sm',    r.sm);
        root.style.setProperty('--tblr-border-radius-lg',    r.lg);
        root.style.setProperty('--tblr-border-radius-xl',    r.xl);
        root.style.setProperty('--tblr-border-radius-2xl',   r.xxl);
        root.style.setProperty('--bs-border-radius',         r.base);
        root.style.setProperty('--bs-border-radius-sm',      r.sm);
        root.style.setProperty('--bs-border-radius-lg',      r.lg);
        root.style.setProperty('--bs-border-radius-xl',      r.xl);
        root.style.setProperty('--bs-border-radius-xxl',     r.xxl);
    }

    // Lighten (+) or darken (–) a hex color by `pct` percent
    function shadeHex(hex, pct) {
        var n = parseInt(hex.replace('#',''), 16);
        var amt = Math.round(2.55 * pct);
        var r = Math.min(255, Math.max(0, (n >> 16) + amt));
        var g = Math.min(255, Math.max(0, ((n >> 8) & 0xff) + amt));
        var b = Math.min(255, Math.max(0, (n & 0xff) + amt));
        return '#' + ((1 << 24) | (r << 16) | (g << 8) | b).toString(16).slice(1);
    }

    // ── Active-state sync for all panel buttons ───────────────────────────────
    function syncPanel(s) {
        function mark(selector, key, val) {
            document.querySelectorAll(selector).forEach(function (el) {
                el.classList.toggle('ts-active', String(el.dataset[key]) === String(val));
            });
        }
        mark('.ts-mode-btn',    'mode',   s.theme);
        mark('.ts-color-swatch','color',  s.color);
        mark('.ts-font-btn',    'font',   s.font);
        mark('.ts-base-btn',    'base',   s.base);
        mark('.ts-radius-btn',  'radius', s.radius);
    }

    // ── Wire up panel after DOM ready ─────────────────────────────────────────
    var current = load();
    apply(current);   // <-- runs immediately (before DOMContentLoaded) for flash-free load

    document.addEventListener('DOMContentLoaded', function () {
        syncPanel(current);

        document.querySelectorAll('.ts-mode-btn').forEach(function (el) {
            el.addEventListener('click', function () {
                current.theme = el.dataset.mode;
                apply(current);
                syncPanel(current);
            });
        });
        document.querySelectorAll('.ts-color-swatch').forEach(function (el) {
            el.addEventListener('click', function () {
                current.color = el.dataset.color;
                apply(current);
                syncPanel(current);
            });
        });
        document.querySelectorAll('.ts-font-btn').forEach(function (el) {
            el.addEventListener('click', function () {
                current.font = el.dataset.font;
                apply(current);
                syncPanel(current);
            });
        });
        document.querySelectorAll('.ts-base-btn').forEach(function (el) {
            el.addEventListener('click', function () {
                current.base = el.dataset.base;
                apply(current);
                syncPanel(current);
            });
        });
        document.querySelectorAll('.ts-radius-btn').forEach(function (el) {
            el.addEventListener('click', function () {
                current.radius = parseFloat(el.dataset.radius);
                apply(current);
                syncPanel(current);
            });
        });

        // Reset
        var resetBtn = document.getElementById('tsReset');
        if (resetBtn) {
            resetBtn.addEventListener('click', function () {
                current = Object.assign({}, DEFAULTS);
                apply(current);
                syncPanel(current);
            });
        }

        // Save
        var saveBtn = document.getElementById('tsSave');
        if (saveBtn) {
            saveBtn.addEventListener('click', function () {
                save(current);
                var oc = document.getElementById('themeSettingsPanel');
                if (oc && window.bootstrap) {
                    var inst = bootstrap.Offcanvas.getInstance(oc);
                    if (inst) inst.hide();
                }
                var orig = saveBtn.innerHTML;
                saveBtn.innerHTML = '<i class="bi bi-check2-all me-1"></i>Saved!';
                saveBtn.disabled = true;
                setTimeout(function () {
                    saveBtn.innerHTML = orig;
                    saveBtn.disabled = false;
                }, 1800);
            });
        }
    });

    // Expose for external use
    window.appTheme = { apply: apply, load: load, save: save, current: function () { return current; } };

}());
