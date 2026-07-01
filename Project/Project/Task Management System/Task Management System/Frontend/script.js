const apiUrl = "https://localhost:7266/api";



// ================= USER ADD =================


function addUser() {


    let userName =
        document.getElementById("userName").value;


    let email =
        document.getElementById("email").value;



    if (userName.trim() === "") {
        alert("Please enter user name");
        return;
    }



    if (email.trim() === "") {
        alert("Please enter email");
        return;
    }



    let user =
    {
        userName: userName,

        email: email
    };



    fetch(apiUrl + "/User",
        {

            method: "POST",

            headers:
            {
                "Content-Type": "application/json"
            },


            body: JSON.stringify(user)

        })


        .then(response => response.text())


        .then(data => {


            alert(data);


            loadUsers();

            loadUserDropdown();


        });



}





// ================= LOAD USERS =================



function loadUsers() {

    fetch(apiUrl + "/User")


        .then(response => response.json())


        .then(data => {


            let output = "";



            data.forEach(user => {


                output += `


            <div class="card">

            <p>

            ID : ${user.userId}

            <br>

            Name : ${user.userName}

            <br>

            Email : ${user.email}


            </p>


            </div>


            `;


            });



            document.getElementById("users").innerHTML = output;



        });


}







// ================= USER DROPDOWN =================



function loadUserDropdown() {

    fetch(apiUrl + "/User")

        .then(response => response.json())

        .then(data => {


            let dropdown =
                document.getElementById("userId");


            dropdown.innerHTML = `

        <option value="">
        Select User ID
        </option>

        `;



            data.forEach(user => {


                dropdown.innerHTML += `

            <option value="${user.userId}">

            ${user.userId}

            </option>

            `;


            });



        });


}








// ================= ADD TASK =================



function addTask() {


    let title =
        document.getElementById("title").value;



    let description =
        document.getElementById("description").value;



    let status =
        document.getElementById("status").value;



    let userId =
        document.getElementById("userId").value;




    if (title.trim() === "") {
        alert("Please enter task title");
        return;
    }


    if (description.trim() === "") {
        alert("Please enter description");
        return;
    }


    if (status.trim() === "") {
        alert("Please enter status");
        return;
    }


    if (userId === "") {
        alert("Please select user");
        return;
    }




    let task =
    {

        title: title,

        description: description,

        status: status,

        userId: Number(userId)

    };





    fetch(apiUrl + "/Task",
        {

            method: "POST",

            headers:
            {
                "Content-Type": "application/json"
            },


            body: JSON.stringify(task)


        })



        .then(response => response.text())



        .then(data => {


            alert(data);


            loadTasks();


        });



}








// ================= LOAD TASKS =================



function loadTasks() {


    fetch(apiUrl + "/Task")


        .then(response => response.json())


        .then(data => {


            let output = "";



            data.forEach(task => {


                output += `


            <div class="card">


            <h3>
            ${task.title}
            </h3>



            <p>
            ${task.description}
            </p>



            <p>
            Status : ${task.status}
            </p>



            <p>
            User ID : ${task.userId}
            </p>




            <button class="delete"
            onclick="deleteTask(${task.taskId})">

            Delete

            </button>




            <button class="update"
            onclick="updateTask(${task.taskId})">

            Update

            </button>




            </div>


            `;


            });



            document.getElementById("tasks").innerHTML = output;



        });


}







// ================= DELETE =================



function deleteTask(id) {


    fetch(apiUrl + "/Task/" + id,
        {

            method: "DELETE"

        })



        .then(response => response.text())


        .then(data => {


            alert(data);


            loadTasks();


        });



}







// ================= UPDATE =================



function updateTask(id) {


    let title =
        prompt("Enter new title");



    let description =
        prompt("Enter new description");



    let status =
        prompt("Enter new status");



    let userId =
        prompt("Enter user id");




    let task =
    {

        taskId: id,

        title: title,

        description: description,

        status: status,

        userId: Number(userId)

    };





    fetch(apiUrl + "/Task/" + id,
        {

            method: "PUT",

            headers:
            {
                "Content-Type": "application/json"
            },


            body: JSON.stringify(task)


        })


        .then(response => response.text())


        .then(data => {


            alert(data);


            loadTasks();


        });



}






// ================= PAGE LOAD =================



loadUsers();

loadUserDropdown();

loadTasks();