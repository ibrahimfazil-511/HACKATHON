const users = document.getElementById('user')
const role = document.getElementById('role')
const emailel = document.getElementById('email')
const passel = document.getElementById('password')


document.querySelector(".btn").addEventListener('click', () => {
    let res = {
        email: emailel.value,
        password: passel.value
    }

    localStorage.getItem(res, JSON.stringify('res'))
    1
})