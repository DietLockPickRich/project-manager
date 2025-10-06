import {clientApi} from "./api.js";

document.addEventListener("DOMContentLoaded", function() {
    console.log("Whole page is loaded");
    const clientListTbody = document.getElementById("clientListTbody");
    
    async function loadClients() {
        try {
            const data = await clientApi.getAllClients();
            renderClients(data.clients);
        } catch (error) {
            console.error("Failed to fetch clients", error);
            clientListTbody.innerHTML = `<tr><td colspan='4' class='text-danger'>Failed to load data ${error.message}</td></tr>`;
        }
    }

    //todo: change IDs of each td to classes, otherwise the IDs will be duplicated. They are IDs, so they shouldn't be duplicated lol
    function renderClients(clients) {
        let tableHtml = '';
        if (clients.length === 0) {
            tableHtml = "<tr><td colspan='7'>No clients found.</td></tr>";
        } else {
            clients.forEach(client => {
                const projectCells = client.projects.map(p => p.projectName).join('<br>') || 'N/A';
                tableHtml += `
                <tr data-client-id="${client.id}">
                    <td class="content" id="clientId">${client.id}</td>
                    <td class="content" id="clientName">${client.clientName}</td>
                    <td class="content" id="contactPerson">${client.contactPerson}</td>
                    <td class="content" id="clientNumber">${client.clientNumber}</td>
                    <td class="content" id="clientDateAdded">${client.dateAdded}</td>
                    <td class="content" id="projects">${projectCells}</td>
                    <td>
                        <button type="button" class="btnn btn-edit" data-bs-toggle="modal" data-bs-target="#exampleModal"></button>
                        <button type="button" class="btnn btn-delete"></button>
                    </td>
                </tr>
                `;
            });
        }
        clientListTbody.innerHTML = tableHtml;
    }

    async function deleteClient(clientId){
        console.log(`Deleted Client ${clientId}`);
        
        try {
            await clientApi.deleteClient(clientId);
            const element = await document.querySelector(`tr[data-client-id="${clientId}"]`)
            element.remove();
        }catch (error) {
            console.log("Failed to delete client", error);
        }
    }
    
    //todo: implement patching functionality. So it does a patch request to the server by taking the values out of the textboxes. I think I don't have to send the whole Client to the server. But I also think that I would have to check on the frontend if something changed, so I can send just the thing that changed.
    //todo: add css styling for btn-save
    const saveButton = document.getElementById("saveButton");
    saveButton.addEventListener("click", async function(event){
        const clientId = modalClientId;
        const originalValues = modalOriginalValues;
        const patchDoc = [];
        
        const clientName = inputClientName.value;
        const contactPerson = inputContactPerson.value;
        const clientNumber = inputClientNumber.value;
        
        if (originalValues.clientName !== clientName) {
            patchDoc.push({ op: "replace", path: "/ClientName", value: clientName });
        }
        
        if (originalValues.contactPerson !== contactPerson) {
            if (contactPerson){
                patchDoc.push({ op: "replace", path: "/ContactPerson", value: contactPerson });
            } else {
                patchDoc.push({ op: "remove", path: "/ContactPerson" });
            }
        }
        
        if (originalValues.clientNumber !== clientNumber) {
            patchDoc.push({ op: "replace", path: "/ClientNumber", value: clientNumber });
        }
        
        if (patchDoc.length === 0){
            console.log("No changes, patching nothing.")
        }
        
        try {
            const data = await clientApi.patchClient(clientId, patchDoc);
            location.reload();
            // todo: don't reload the whole page. Change the data dynamically.
        } catch (error) {
            alert('A network error occurred. Please try again.');
            console.error('Fetch error:', error);
        }
    });
  
  clientListTbody.addEventListener("click", function(event){
      if (event.target.classList.contains("btn-delete")){
          const row = event.target.closest("tr");
          const clientId = row.dataset.clientId;
          console.log("clientid: "+clientId);
          deleteClient(clientId);
      }
  })

    const editModal = document.getElementById('exampleModal');
    const inputClientName = document.getElementById('inputClientName');
    const inputContactPerson = document.getElementById('inputContactPerson');
    const inputClientNumber = document.getElementById('inputClientNumber');
    const inputDateAdded = document.getElementById('inputDateAdded');
    let modalClientId;
    let modalOriginalValues;
    
    editModal.addEventListener('show.bs.modal', function (event) {
        const button = event.relatedTarget;
        const row = button.closest('tr');
        const clientId = row.dataset.clientId;
        modalClientId = clientId;
        
        const clientName = row.querySelector('#clientName').textContent.trim();
        const contactPerson = row.querySelector('#contactPerson').textContent.trim();
        const clientNumber = row.querySelector('#clientNumber').textContent.trim();
        const dateAdded = row.querySelector('#clientDateAdded').textContent.trim();
        
        inputClientName.value = clientName;
        inputContactPerson.value = contactPerson;
        inputClientNumber.value = clientNumber;
        inputDateAdded.value = dateAdded;
        
        modalOriginalValues = {
            clientName: clientName,
            contactPerson: contactPerson,
            clientNumber: clientNumber,
        };
        
        const modalTitle = editModal.querySelector('.modal-title');
        modalTitle.textContent = `Editing Client: ${clientName} (ID: ${clientId})`;
    });
    
loadClients();
})
//todo: change css to flexbox or whatever. Something easy and kind of okay working