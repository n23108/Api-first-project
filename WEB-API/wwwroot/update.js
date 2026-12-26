const obj = JSON.parse(sessionStorage.getItem("currentUser"))

document.querySelector(".userName").value = obj.userName
document.querySelector(".pass").value = ""
document.querySelector(".finame").value = obj.firstName
document.querySelector(".laname").value = obj.lastName
const update = async () => {
    const userToUpdate = {
        userName: document.querySelector(".userName").value,
        password: document.querySelector(".pass").value,
        firstName: document.querySelector(".finame").value,
        lastName: document.querySelector(".laname").value,
    }
    const userId = obj.id;
    const responsePut = await fetch(`api/users/${userId}`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(userToUpdate)
    });
    if (responsePut.status == 400) {
        alert("סיסמה חלשה מידי אנא בחר אחת חזקה יותר")
    }
    else if (responsePut.status == 409) {
        alert("שם המשתמש כבר תפוס, אנא בחר שם אחר")
    }
    else
    if (responsePut.ok) {
        const { password, ...userDetails } = userToUpdate;
        sessionStorage.setItem("currentUser", JSON.stringify({ id: userId, ...userDetails }));
        alert("The user has updated");
    }
    else
        throw new Error("error updating");
}




