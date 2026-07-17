(function () {
    "use strict";

    toastr.options = { positionClass: "toast-top-right", timeOut: 3500, progressBar: true, newestOnTop: true };

    const Ems = window.Ems = {};

    Ems.antiForgeryToken = () => document.querySelector('meta[name="af-token"]')?.getAttribute("content") || "";
    Ems.t = (key) => (window.EmsI18n && window.EmsI18n[key]) || key;

    Ems.fetchJson = async function (url, options) {
        options = options || {};
        options.headers = Object.assign({ "RequestVerificationToken": Ems.antiForgeryToken() }, options.headers || {});
        const res = await fetch(url, options);
        const text = await res.text();
        let data = null;
        try { data = text ? JSON.parse(text) : null; } catch { data = null; }
        if (!res.ok) throw new Error((data && data.error) || res.statusText);
        return data;
    };

    Ems.money = (v) => (v == null ? "" : Number(v).toLocaleString(undefined, { maximumFractionDigits: 2 }));
    Ems.num = (v) => (v == null ? "" : Number(v).toLocaleString());

    Ems.statusBadge = function (status) {
        const map = {
            Draft: "text-bg-secondary", PendingApproval: "text-bg-warning", Approved: "text-bg-info",
            Posted: "text-bg-success", Rejected: "text-bg-danger", Cancelled: "text-bg-dark",
            InProgress: "text-bg-warning", Completed: "text-bg-info"
        };
        return `<span class="badge ${map[status] || "text-bg-secondary"} badge-status">${status}</span>`;
    };

    Ems.docActions = function (entity, row) {
        const details = `<a class="btn btn-sm btn-outline-primary me-1" href="/${entity}/Details/${row.id}"><i class="bi bi-eye"></i></a>`;
        const post = (row.status === "Draft")
            ? `<button class="btn btn-sm btn-success" onclick="Ems.postDocument('${entity}', ${row.id})"><i class="bi bi-check2-circle"></i></button>`
            : "";
        return details + post;
    };

    // Sidebar + theme + mobile
    document.addEventListener("DOMContentLoaded", function () {
        const toggle = document.getElementById("emsSidebarToggle");
        if (toggle) {
            toggle.addEventListener("click", function () {
                if (window.innerWidth <= 768) {
                    document.body.classList.toggle("ems-mobile-open");
                } else {
                    document.body.classList.toggle("ems-collapsed");
                    localStorage.setItem("ems-collapsed", document.body.classList.contains("ems-collapsed"));
                }
            });
        }
        if (localStorage.getItem("ems-collapsed") === "true") document.body.classList.add("ems-collapsed");

        const themeToggle = document.getElementById("emsThemeToggle");
        const applyTheme = (t) => {
            document.documentElement.setAttribute("data-bs-theme", t);
            localStorage.setItem("ems-theme", t);
            if (themeToggle) themeToggle.innerHTML = t === "dark" ? '<i class="bi bi-sun"></i>' : '<i class="bi bi-moon-stars"></i>';
        };
        applyTheme(localStorage.getItem("ems-theme") || "light");
        if (themeToggle) themeToggle.addEventListener("click", () => applyTheme(document.documentElement.getAttribute("data-bs-theme") === "dark" ? "light" : "dark"));
    });

    Ems.dtLanguage = function () {
        const lang = document.documentElement.getAttribute("lang");
        if (lang === "vi") return { url: "https://cdn.datatables.net/plug-ins/1.13.7/i18n/vi.json" };
        if (lang === "zh") return { url: "https://cdn.datatables.net/plug-ins/1.13.7/i18n/zh.json" };
        return {};
    };

    /**
     * Editable document line grid. config: { columns:[{name,label,type,options,width}], addLabel }
     * Renders into #lineTable tbody; collect() returns the array of line objects.
     */
    Ems.LineEditor = function (config) {
        const tbody = document.querySelector("#lineTable tbody");

        const cell = (c) => {
            if (c.type === "select") {
                const opts = (c.options || []).map(o => `<option value="${o.v}">${o.t}</option>`).join("");
                return `<td><select class="form-select form-select-sm ln-${c.name}" data-name="${c.name}"><option value="">${Ems.t("Common.SelectOption")}</option>${opts}</select></td>`;
            }
            const step = c.type === "number" ? 'step="any"' : "";
            return `<td><input class="form-control form-control-sm" type="${c.type || "text"}" data-name="${c.name}" ${step} value="${c.type === "number" ? 0 : ""}"></td>`;
        };

        const addRow = () => {
            const tr = document.createElement("tr");
            tr.innerHTML = config.columns.map(cell).join("") +
                `<td class="text-end"><button type="button" class="btn btn-sm btn-outline-danger ln-del"><i class="bi bi-x-lg"></i></button></td>`;
            tbody.appendChild(tr);
            $("select", tr).select2({ theme: "bootstrap-5", width: "100%" });
        };

        document.getElementById("addLineBtn").addEventListener("click", addRow);
        tbody.addEventListener("click", (e) => {
            const btn = e.target.closest(".ln-del");
            if (btn) btn.closest("tr").remove();
        });
        addRow();

        return {
            collect() {
                const rows = [];
                tbody.querySelectorAll("tr").forEach(tr => {
                    const row = {};
                    let empty = true;
                    tr.querySelectorAll("[data-name]").forEach(el => {
                        row[el.dataset.name] = el.value;
                        if (el.value && el.value !== "0") empty = false;
                    });
                    if (!empty) rows.push(row);
                });
                return rows;
            }
        };
    };

    Ems.submitDocument = async function (entity, payload) {
        try {
            const res = await Ems.fetchJson(`/${entity}/Create`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });
            toastr.success(Ems.t("Common.SavedSuccess"));
            setTimeout(() => window.location.href = `/${entity}`, 600);
            return res;
        } catch (e) { toastr.error(e.message); }
    };

    Ems.postDocument = function (entity, id) {
        Swal.fire({
            title: Ems.t("Common.ConfirmPost"), text: Ems.t("Common.ConfirmPostText"),
            icon: "question", showCancelButton: true,
            confirmButtonText: Ems.t("Common.Post"), cancelButtonText: Ems.t("Common.Cancel")
        }).then(async (r) => {
            if (!r.isConfirmed) return;
            try {
                await Ems.fetchJson(`/${entity}/Post/${id}`, { method: "POST" });
                toastr.success(Ems.t("Common.PostedSuccess"));
                if (window.emsDocTable) window.emsDocTable.ajax.reload(null, false);
            } catch (e) { toastr.error(e.message); }
        });
    };

    /** Read-only server-side DataTable. config: { entity, columns, order } */
    Ems.ReadGrid = function (config) {
        return $("#emsGrid").DataTable({
            processing: true,
            serverSide: true,
            responsive: true,
            language: Ems.dtLanguage(),
            ajax: {
                url: `/${config.entity}/List`,
                type: "POST",
                headers: { "RequestVerificationToken": Ems.antiForgeryToken() }
            },
            columns: config.columns,
            order: config.order || [[0, "asc"]]
        });
    };

    const buildField = (f, value) => {
        const id = "f_" + f.name;
        let control;
        if (f.type === "select") {
            const opts = (f.options || []).map(o => `<option value="${o.v}" ${String(o.v) === String(value ?? "") ? "selected" : ""}>${o.t}</option>`).join("");
            const blank = f.required ? "" : `<option value="">${Ems.t("Common.SelectOption")}</option>`;
            control = `<select class="form-select ems-select2" id="${id}" name="${f.name}" ${f.required ? "required" : ""}>${blank}${opts}</select>`;
        } else if (f.type === "checkbox") {
            control = `<div class="form-check form-switch"><input class="form-check-input" type="checkbox" id="${id}" name="${f.name}" ${value ? "checked" : ""}></div>`;
        } else if (f.type === "textarea") {
            control = `<textarea class="form-control" id="${id}" name="${f.name}">${value ?? ""}</textarea>`;
        } else {
            const step = f.type === "number" ? 'step="any"' : "";
            control = `<input class="form-control" type="${f.type || "text"}" id="${id}" name="${f.name}" value="${value ?? ""}" ${step} ${f.required ? "required" : ""}>`;
        }
        return `<div class="col-md-${f.col || 6} mb-3"><label class="form-label" for="${id}">${f.label}${f.required ? ' <span class="text-danger">*</span>' : ""}</label>${control}</div>`;
    };

    /**
     * Shared modal form used by Crud and CrudTree.
     * config: { entity, fields, idField }; onSaved() runs after a successful save.
     * Returns { openForm(entity, presets) } where presets override field values (e.g. a parent id).
     */
    Ems.FormModal = function (config, onSaved) {
        const idField = config.idField || "id";
        const modal = new bootstrap.Modal(document.getElementById("emsModal"));
        const form = document.getElementById("emsForm");
        const formBody = document.getElementById("emsFormBody");
        const modalTitle = document.getElementById("emsModalTitle");

        const openForm = (entity, presets) => {
            form.reset();
            const valueOf = (f) => {
                if (presets && Object.prototype.hasOwnProperty.call(presets, f.name)) return presets[f.name];
                return entity ? entity[f.name] : f.default;
            };
            formBody.innerHTML = `<div class="row">${config.fields.map(f => buildField(f, valueOf(f))).join("")}</div>`;
            document.getElementById("f_id").value = entity ? entity[idField] : "";
            modalTitle.textContent = entity ? Ems.t("Common.Edit") : Ems.t("Common.Create");
            $(".ems-select2", formBody).select2({ theme: "bootstrap-5", dropdownParent: $("#emsModal") });
            modal.show();
        };

        const createBtn = document.getElementById("emsCreateBtn");
        if (createBtn) createBtn.addEventListener("click", () => openForm(null));

        form.addEventListener("submit", async function (e) {
            e.preventDefault();
            if (!form.checkValidity()) { form.reportValidity(); return; }
            const fd = new FormData(form);
            const payload = {};
            config.fields.forEach(f => {
                if (f.type === "checkbox") payload[f.name] = document.getElementById("f_" + f.name).checked;
                else payload[f.name] = fd.get(f.name);
            });
            payload[idField] = document.getElementById("f_id").value || null;
            try {
                await Ems.fetchJson(`/${config.entity}/Save`, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(payload)
                });
                toastr.success(Ems.t("Common.SavedSuccess"));
                modal.hide();
                if (onSaved) onSaved();
            } catch (err) { toastr.error(err.message); }
        });

        return { openForm };
    };

    /**
     * Reusable AJAX CRUD grid + modal form.
     * config: { entity, columns, fields, idField, canDelete }
     */
    Ems.Crud = function (config) {
        const idField = config.idField || "id";
        const fm = Ems.FormModal(config, () => table.ajax.reload(null, false));

        const table = $("#emsGrid").DataTable({
            processing: true,
            serverSide: true,
            responsive: true,
            language: Ems.dtLanguage(),
            ajax: {
                url: `/${config.entity}/List`,
                type: "POST",
                headers: { "RequestVerificationToken": Ems.antiForgeryToken() }
            },
            columns: config.columns.concat([{
                data: idField, orderable: false, searchable: false, className: "text-end",
                render: function (id) {
                    const del = config.canDelete === false ? "" :
                        `<button class="btn btn-sm btn-outline-danger ems-del" data-id="${id}"><i class="bi bi-trash"></i></button>`;
                    return `<button class="btn btn-sm btn-outline-primary me-1 ems-edit" data-id="${id}"><i class="bi bi-pencil"></i></button>${del}`;
                }
            }]),
            order: [[0, "asc"]]
        });

        $("#emsGrid tbody").on("click", ".ems-edit", async function () {
            try {
                const entity = await Ems.fetchJson(`/${config.entity}/Get/${$(this).data("id")}`);
                fm.openForm(entity);
            } catch (e) { toastr.error(e.message); }
        });

        $("#emsGrid tbody").on("click", ".ems-del", function () {
            const id = $(this).data("id");
            Swal.fire({
                title: Ems.t("Common.ConfirmDelete"), text: Ems.t("Common.ConfirmDeleteText"),
                icon: "warning", showCancelButton: true,
                confirmButtonText: Ems.t("Common.Delete"), cancelButtonText: Ems.t("Common.Cancel"),
                confirmButtonColor: "#dc3545"
            }).then(async (r) => {
                if (!r.isConfirmed) return;
                try {
                    await Ems.fetchJson(`/${config.entity}/Delete/${id}`, { method: "POST" });
                    toastr.success(Ems.t("Common.DeletedSuccess"));
                    table.ajax.reload(null, false);
                } catch (e) { toastr.error(e.message); }
            });
        });

        return table;
    };

    /**
     * Hierarchical CRUD tree + modal form. Renders an expand/collapse tree from a flat
     * list returned by GET /{entity}/Tree ([{ id, code, name, parentId, isActive, itemCount }]).
     * config: { entity, fields, parentField, container }
     */
    Ems.CrudTree = function (config) {
        const parentField = config.parentField || "parentCategoryId";
        const container = document.getElementById(config.container || "emsTree");
        const collapsed = new Set(JSON.parse(localStorage.getItem(`ems-tree-collapsed-${config.entity}`) || "[]"));

        const persist = () => localStorage.setItem(`ems-tree-collapsed-${config.entity}`, JSON.stringify([...collapsed]));

        const buildForest = (rows) => {
            const byId = new Map(rows.map(r => [r.id, Object.assign({ children: [] }, r)]));
            const roots = [];
            byId.forEach(n => {
                const parent = n.parentId != null ? byId.get(n.parentId) : null;
                if (parent) parent.children.push(n); else roots.push(n);
            });
            const sortRec = (list) => {
                list.sort((a, b) => String(a.code).localeCompare(String(b.code)));
                list.forEach(n => sortRec(n.children));
            };
            sortRec(roots);
            return roots;
        };

        const statusBadge = (active) => active
            ? `<span class="badge text-bg-success badge-status">${Ems.t("Common.Active")}</span>`
            : `<span class="badge text-bg-secondary badge-status">${Ems.t("Common.Inactive")}</span>`;

        const nodeHtml = (n, depth) => {
            const hasKids = n.children.length > 0;
            const isCollapsed = collapsed.has(n.id);
            const chevron = hasKids
                ? `<i class="bi ${isCollapsed ? "bi-chevron-right" : "bi-chevron-down"} ems-tree-toggle" data-id="${n.id}" role="button"></i>`
                : `<i class="bi bi-dot text-muted"></i>`;
            const icon = hasKids ? "bi-folder2" : "bi-tag";
            const count = (n.itemCount ? `<span class="badge rounded-pill text-bg-light ms-2" title="${Ems.t("Categories.ItemCount")}">${n.itemCount}</span>` : "");
            const row = `<div class="ems-tree-row d-flex align-items-center justify-content-between py-2 px-2 border-bottom" data-id="${n.id}" style="padding-left:${depth * 1.75 + 0.5}rem">
                <div class="d-flex align-items-center gap-2 text-truncate">
                    <span class="ems-tree-gutter">${chevron}</span>
                    <i class="bi ${icon} text-primary"></i>
                    <span class="fw-semibold">${n.code}</span>
                    <span class="text-muted text-truncate">${n.name}</span>
                    ${count}
                </div>
                <div class="d-flex align-items-center gap-2 flex-shrink-0">
                    ${statusBadge(n.isActive)}
                    <button class="btn btn-sm btn-outline-secondary ems-tree-add" data-id="${n.id}" title="${Ems.t("Categories.AddChild")}"><i class="bi bi-plus-lg"></i></button>
                    <button class="btn btn-sm btn-outline-primary ems-tree-edit" data-id="${n.id}"><i class="bi bi-pencil"></i></button>
                    <button class="btn btn-sm btn-outline-danger ems-tree-del" data-id="${n.id}"><i class="bi bi-trash"></i></button>
                </div>
            </div>`;
            const childrenHtml = hasKids
                ? `<div class="ems-tree-children" data-parent="${n.id}" ${isCollapsed ? 'style="display:none"' : ""}>${n.children.map(c => nodeHtml(c, depth + 1)).join("")}</div>`
                : "";
            return `<div class="ems-tree-node">${row}${childrenHtml}</div>`;
        };

        const render = (forest) => {
            container.innerHTML = forest.length
                ? forest.map(n => nodeHtml(n, 0)).join("")
                : `<div class="text-muted text-center py-4">${Ems.t("Common.NoData")}</div>`;
        };

        let forest = [];
        const reload = async () => {
            const rows = await Ems.fetchJson(`/${config.entity}/Tree`);
            forest = buildForest(rows);
            render(forest);
        };

        const fm = Ems.FormModal(config, reload);

        container.addEventListener("click", async (e) => {
            const toggle = e.target.closest(".ems-tree-toggle");
            if (toggle) {
                const id = Number(toggle.dataset.id);
                const kids = container.querySelector(`.ems-tree-children[data-parent="${id}"]`);
                if (collapsed.has(id)) { collapsed.delete(id); if (kids) kids.style.display = ""; toggle.classList.replace("bi-chevron-right", "bi-chevron-down"); }
                else { collapsed.add(id); if (kids) kids.style.display = "none"; toggle.classList.replace("bi-chevron-down", "bi-chevron-right"); }
                persist();
                return;
            }
            const add = e.target.closest(".ems-tree-add");
            if (add) { const presets = {}; presets[parentField] = Number(add.dataset.id); fm.openForm(null, presets); return; }
            const edit = e.target.closest(".ems-tree-edit");
            if (edit) {
                try { fm.openForm(await Ems.fetchJson(`/${config.entity}/Get/${edit.dataset.id}`)); }
                catch (err) { toastr.error(err.message); }
                return;
            }
            const del = e.target.closest(".ems-tree-del");
            if (del) {
                const id = del.dataset.id;
                Swal.fire({
                    title: Ems.t("Common.ConfirmDelete"), text: Ems.t("Common.ConfirmDeleteText"),
                    icon: "warning", showCancelButton: true,
                    confirmButtonText: Ems.t("Common.Delete"), cancelButtonText: Ems.t("Common.Cancel"),
                    confirmButtonColor: "#dc3545"
                }).then(async (r) => {
                    if (!r.isConfirmed) return;
                    try { await Ems.fetchJson(`/${config.entity}/Delete/${id}`, { method: "POST" }); toastr.success(Ems.t("Common.DeletedSuccess")); reload(); }
                    catch (err) { toastr.error(err.message); }
                });
            }
        });

        const setAll = (collapse) => {
            container.querySelectorAll(".ems-tree-children").forEach(el => {
                const id = Number(el.dataset.parent);
                el.style.display = collapse ? "none" : "";
                if (collapse) collapsed.add(id); else collapsed.delete(id);
            });
            container.querySelectorAll(".ems-tree-toggle").forEach(t =>
                t.className = `bi ${collapse ? "bi-chevron-right" : "bi-chevron-down"} ems-tree-toggle`);
            persist();
        };
        const expandBtn = document.getElementById("emsTreeExpandAll");
        const collapseBtn = document.getElementById("emsTreeCollapseAll");
        if (expandBtn) expandBtn.addEventListener("click", () => setAll(false));
        if (collapseBtn) collapseBtn.addEventListener("click", () => setAll(true));

        reload();
        return { reload };
    };
})();
