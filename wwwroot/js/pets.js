document.addEventListener("DOMContentLoaded", () => {
    initMaterialize();
    bindCreateButton();
    bindSaveButton();
    bindGlobalEvents();
    bindSpeciesChange();
});

let mode = "create";

function initMaterialize() {
    M.Modal.init(document.querySelectorAll(".modal"));
    M.FormSelect.init(document.querySelectorAll("select"));
}

function bindCreateButton() {
    const btn = document.getElementById("btnNewPet");

    if (!btn) return;

    btn.addEventListener("click", openCreateModal);
}

function openCreateModal() {
    mode = "create";

    document.getElementById("modalTitle").textContent =
        "Nueva Mascota";

    document.getElementById("btnSavePet").textContent =
        "Guardar";

    clearForm();

    const modal = M.Modal.getInstance(
        document.getElementById("petModal")
    );

    modal.open();
}

function clearForm() {
    document.getElementById("petId").value = "";
    document.getElementById("name").value = "";
    document.getElementById("age").value = "";
    document.getElementById("weight").value = "";

    document.getElementById("sex").value = "";
    document.getElementById("ownerId").value = "";
    document.getElementById("speciesId").value = "";

    document.getElementById("breedId").innerHTML =
        `<option value="" disabled selected>Seleccione</option>`;

    M.updateTextFields();
    refreshSelects();
}

function refreshSelects() {
    M.FormSelect.init(document.querySelectorAll("select"));
}

function bindSaveButton() {
    document.getElementById("btnSavePet")
        .addEventListener("click", savePet);
}

async function savePet(e) {

    if (e) e.preventDefault();

    const id = document.getElementById("petId").value;

    const pet = {
        Name: document.getElementById("name").value,
        Age: parseInt(document.getElementById("age").value),
        Weight: parseFloat(document.getElementById("weight").value),
        Sex: document.getElementById("sex").value,
        OwnerId: parseInt(document.getElementById("ownerId").value),
        BreedId: parseInt(document.getElementById("breedId").value)
    };

    let url = "/Pets/CreateAjax";
    let method = "POST";

    if (mode === "edit") {
        url = `/Pets/EditAjax/${id}`;
        method = "PUT";
    }

    const response = await fetch(url, {
        method,
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(pet)
    });

    const result = await response.json();

    if (!result.success) {
        showToast("error", result.message);
        return;
    }

    if (mode === "create") {
        addRow(result.data);
    } else {
        updateRow(result.data);
    }

    const modal = M.Modal.getInstance(
        document.getElementById("petModal")
    );

    modal.close();

    clearForm();

    Swal.fire({
        icon: "success",
        title: result.message,
        timer: 2000,
        showConfirmButton: false
    });
}

function addRow(pet) {

    const tbody = document.getElementById("petsTable");

    const row = `
        <tr id="row-${pet.id}">
            <td>${pet.name}</td>
            <td>${pet.age}</td>
            <td>${pet.weight} kg</td>
            <td>${pet.sex}</td>
            <td>${pet.ownerName}</td>
            <td>${pet.speciesName}</td>
            <td>${pet.breedName}</td>
            <td>
                <button class="btn-small orange btn-edit"
                        data-id="${pet.id}">
                    <i class="material-icons-round">edit</i>
                </button>

                <button class="btn-small red btn-delete"
                        data-id="${pet.id}">
                    <i class="material-icons-round">delete</i>
                </button>
            </td>
        </tr>
    `;

    tbody.insertAdjacentHTML("beforeend", row);
}

function updateRow(pet) {

    const row = document.getElementById(`row-${pet.id}`);

    row.children[0].textContent = pet.name;
    row.children[1].textContent = pet.age;
    row.children[2].textContent = pet.weight + " kg";
    row.children[3].textContent = pet.sex;
    row.children[4].textContent = pet.ownerName;
    row.children[5].textContent = pet.speciesName;
    row.children[6].textContent = pet.breedName;
}

function bindGlobalEvents() {

    document.addEventListener("click", (e) => {

        const editBtn = e.target.closest(".btn-edit");
        const deleteBtn = e.target.closest(".btn-delete");

        if (editBtn) {
            openEditModal(editBtn.dataset.id);
        }

        if (deleteBtn) {
            deletePet(deleteBtn.dataset.id);
        }

    });
}

async function openEditModal(id) {

    const response = await fetch(`/Pets/GetById?id=${id}`);
    const result = await response.json();

    if (!result.success) {
        showToast("error", result.message);
        return;
    }

    const pet = result.data;

    mode = "edit";

    document.getElementById("modalTitle").textContent =
        "Editar Mascota";

    document.getElementById("btnSavePet").textContent =
        "Actualizar";

    document.getElementById("petId").value = pet.id;
    document.getElementById("name").value = pet.name;
    document.getElementById("age").value = pet.age;
    document.getElementById("weight").value = pet.weight;

    // primero asignamos selects normales
    document.getElementById("sex").value = pet.sex;
    document.getElementById("ownerId").value = pet.ownerId;
    document.getElementById("speciesId").value = pet.specieId;

    // luego cargamos razas dinámicas
    await loadBreeds(pet.specieId, pet.breedId);

    // luego refrescamos materialize
    setTimeout(() => refreshSelects(), 50);

    M.updateTextFields();

    const modal = M.Modal.getInstance(
        document.getElementById("petModal")
    );

    modal.open();
}

async function deletePet(id) {

    const confirm = await Swal.fire({
        title: "¿Eliminar mascota?",
        icon: "warning",
        showCancelButton: true
    });

    if (!confirm.isConfirmed) return;

    const response = await fetch(`/Pets/Delete/${id}`, {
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

function bindSpeciesChange() {

    document.getElementById("speciesId")
        .addEventListener("change", async function () {

            await loadBreeds(this.value);
        });
}

async function loadBreeds(speciesId, selected = null) {

    const response = await fetch(`/Pets/GetBreeds?id=${speciesId}`);
    const breeds = await response.json();

    const select = document.getElementById("breedId");

    select.innerHTML =
        `<option value="" disabled>Seleccione</option>`;

    breeds.forEach(b => {
        select.innerHTML += `
            <option value="${b.id}">
                ${b.name}
            </option>
        `;
    });

    if (selected) {
        select.value = selected;
    }

    setTimeout(() => {
        M.FormSelect.init(select);
    }, 50);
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