document.addEventListener("DOMContentLoaded", () => {
    initModal();
    bindCreateButton();
    bindSaveButton();
    bindGlobalEvents();
    liveValidation();
});

let mode = "create";

function initModal() {
    M.Modal.init(document.querySelectorAll(".modal"));
}

function bindCreateButton() {
    const btn = document.getElementById("btnNewOwner");

    if (!btn) return;

    btn.addEventListener("click", openCreateModal);
}

function openCreateModal() {
    mode = "create";

    document.getElementById("modalTitle").textContent = "Nuevo Propietario";
    document.getElementById("btnSaveOwner").textContent = "Guardar";

    clearForm();

    const modal = M.Modal.getInstance(
        document.getElementById("ownerModal")
    );

    modal.open();
}

function clearForm() {
    document.getElementById("ownerId").value = "";
    document.getElementById("name").value = "";
    document.getElementById("dni").value = "";
    document.getElementById("phone").value = "";
    document.getElementById("email").value = "";

    document.getElementById("dniError").textContent = "";
    document.getElementById("emailError").textContent = "";

    M.updateTextFields();
}

function bindSaveButton() {
    document.getElementById("btnSaveOwner")
        .addEventListener("click", saveOwner);
}

async function saveOwner() {

    const id = document.getElementById("ownerId").value;

    const owner = {
        name: document.getElementById("name").value,
        dni: document.getElementById("dni").value,
        phone: document.getElementById("phone").value,
        email: document.getElementById("email").value
    };

    let url = "/Owners/CreateAjax";
    let method = "POST";

    if (mode === "edit") {
        url = `/Owners/EditAjax/${id}`;
        method = "PUT";
    }

    const response = await fetch(url, {
        method,
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(owner)
    });

    const result = await response.json();

    if (result.success) {

        if (mode === "create") {
            addRow(result.data);
        } else {
            updateRow(result.data);
        }

        closeModal();

        showToast("success", result.message);

    } else {
        showToast("error", result.message);
    }
}

function addRow(owner) {

    const tbody = document.querySelector("tbody");

    tbody.innerHTML += `
        <tr id="row-${owner.id}">
            <td>${owner.name}</td>
            <td>${owner.dni}</td>
            <td>${owner.phone}</td>
            <td>${owner.email}</td>
            <td>
                <button class="btn-small orange btn-edit"
                    data-id="${owner.id}">
                    <i class="material-icons-round">edit</i>
                </button>

                <button class="btn-small red btn-delete"
                    data-id="${owner.id}">
                    <i class="material-icons-round">delete</i>
                </button>
            </td>
        </tr>
    `;
}

function updateRow(owner) {

    const row = document.getElementById(`row-${owner.id}`);

    row.children[0].textContent = owner.name;
    row.children[1].textContent = owner.dni;
    row.children[2].textContent = owner.phone;
    row.children[3].textContent = owner.email;
}

function closeModal() {
    const modal = M.Modal.getInstance(
        document.getElementById("ownerModal")
    );

    modal.close();
}

function bindGlobalEvents() {

    document.addEventListener("click", async (e) => {

        const editBtn = e.target.closest(".btn-edit");
        const deleteBtn = e.target.closest(".btn-delete");

        if (editBtn) {
            openEditModal(editBtn.dataset.id);
        }

        if (deleteBtn) {
            deleteOwner(deleteBtn.dataset.id);
        }

    });
}

async function openEditModal(id) {

    const response = await fetch(`/Owners/GetById?id=${id}`);
    const result = await response.json();

    if (!result.success) {
        showToast("error", result.message);
        return;
    }

    const owner = result.data;

    mode = "edit";

    document.getElementById("modalTitle").textContent = "Editar Propietario";
    document.getElementById("btnSaveOwner").textContent = "Actualizar";

    document.getElementById("ownerId").value = owner.id;
    document.getElementById("name").value = owner.name;
    document.getElementById("dni").value = owner.dni;
    document.getElementById("phone").value = owner.phone;
    document.getElementById("email").value = owner.email;

    M.updateTextFields();

    const modal = M.Modal.getInstance(
        document.getElementById("ownerModal")
    );

    modal.open();
}

async function deleteOwner(id) {

    const confirm = await Swal.fire({
        title: "¿Eliminar dueño?",
        icon: "warning",
        showCancelButton: true
    });

    if (!confirm.isConfirmed) return;

    const response = await fetch(`/Owners/Delete/${id}`, {
        method: "DELETE"
    });

    const result = await response.json();

    if (result.success) {
        document.getElementById(`row-${id}`).remove();
        showToast("success", result.message);
    } else {
        showToast("error", result.message);
    }
}

function liveValidation() {

    document.getElementById("dni")
        .addEventListener("blur", validateDni);

    document.getElementById("email")
        .addEventListener("blur", validateEmail);
}

async function validateDni() {

    const dni = document.getElementById("dni").value;

    const response = await fetch(`/Owners/ValidateDni?dni=${dni}`);
    const result = await response.json();

    document.getElementById("dniError").textContent =
        result.exists ? "DNI ya registrado" : "";
}

async function validateEmail() {

    const email = document.getElementById("email").value;

    const response = await fetch(`/Owners/ValidateEmail?email=${email}`);
    const result = await response.json();

    document.getElementById("emailError").textContent =
        result.exists ? "Correo ya registrado" : "";
}

function showToast(icon, title) {
    Swal.fire({
        position: "top-end",
        icon,
        title,
        timer: 2000,
        showConfirmButton: false
    });
}