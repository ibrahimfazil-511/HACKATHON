:root {
    --bg: #f4efe6;
    --surface: rgba(255, 250, 243, .92);
    --surface-strong: #fffaf3;
    --text: #1a1f1d;
    --muted: #5f685f;
    --line: rgba(34, 54, 47, .1);
    --primary: #0f766e;
    --primary-strong: #115e59;
    --accent: #f59e0b;
    --shadow: 0 24px 60px rgba(17, 33, 29, .12);
    --radius-xl: 32px;
    --container: 1120px;
    --heading-font: "Space Grotesk", "Segoe UI", sans-serif;
    --body-font: "Plus Jakarta Sans", "Segoe UI", sans-serif;
}

* {
    box-sizing: border-box
}

body {
    margin: 0;
    font-family: var(--body-font);
    color: var(--text);
    min-height: 100vh;
    background:
        radial-gradient(circle at top left, rgba(16, 185, 129, .12), transparent 30%),
        radial-gradient(circle at top right, rgba(245, 158, 11, .16), transparent 28%),
        linear-gradient(180deg, #f7f0e6 0%, #f4efe6 52%, #efe7da 100%);
}

a {
    color: inherit;
    text-decoration: none
}

button,
input,
select {
    font: inherit
}

.container {
    width: min(var(--container), calc(100% - 32px));
    margin: 0 auto
}

.topbar {
    position: sticky;
    top: 0;
    z-index: 20;
    backdrop-filter: blur(14px);
    background: rgba(244, 239, 230, .78);
    border-bottom: 1px solid rgba(29, 45, 42, .08)
}

.nav {
    display: flex;
    align-items: center;
    justify-content: space-between;
    min-height: 78px;
    gap: 20px;
    flex-wrap: wrap
}

.brand {
    display: inline-flex;
    align-items: center;
    gap: 14px;
    font-family: var(--heading-font);
    font-weight: 700;
    letter-spacing: -.04em;
    font-size: 1.15rem
}

.brand-badge {
    width: 44px;
    height: 44px;
    display: grid;
    place-items: center;
    border-radius: 14px;
    background: linear-gradient(135deg, #0f766e 0%, #14b8a6 100%);
    color: #fff;
    box-shadow: var(--shadow);
    font-weight: 800
}

.nav-links {
    display: flex;
    gap: 6px;
    flex-wrap: wrap
}

.nav-links a {
    padding: 10px 14px;
    border-radius: 999px;
    color: var(--muted);
    transition: .2s
}

.nav-links a:hover,
.nav-links a.active {
    background: rgba(15, 118, 110, .1);
    color: var(--primary-strong)
}

h1,
h2,
h3 {
    margin: 0 0 12px;
    font-family: var(--heading-font);
    letter-spacing: -.04em
}

h1 {
    font-size: clamp(2.4rem, 4.4vw, 3.6rem);
    line-height: 1
}

p {
    color: var(--muted);
    line-height: 1.7
}

.eyebrow {
    text-transform: uppercase;
    letter-spacing: .16em;
    font-size: .78rem;
    color: var(--primary-strong);
    font-weight: 800
}

.auth-layout {
    min-height: calc(100vh - 79px);
    display: grid;
    place-items: center;
    padding: 36px 0 56px
}

.auth-wrap {
    width: 100%;
    display: grid;
    gap: 24px;
    grid-template-columns: 1fr 1fr
}

.auth-side,
.auth-card {
    border-radius: var(--radius-xl);
    padding: 38px;
    box-shadow: var(--shadow)
}

.auth-side {
    background: linear-gradient(155deg, #173430, #102926);
    color: #fff;
    position: relative;
    overflow: hidden;
}

.auth-side::after {
    content: "";
    position: absolute;
    inset: auto -10% -32% auto;
    width: 280px;
    height: 280px;
    border-radius: 50%;
    background: radial-gradient(circle, rgba(20, 184, 166, .45), transparent 65%)
}

.auth-side .eyebrow {
    color: #fde68a
}

.auth-side h1 {
    color: #fff
}

.auth-side p,
.auth-side li {
    color: rgba(255, 255, 255, .78)
}

.auth-side ul {
    padding-left: 20px;
    line-height: 1.9;
    margin: 18px 0 0
}

.auth-card {
    background: var(--surface);
    border: 1px solid rgba(255, 255, 255, .6);
    backdrop-filter: blur(14px)
}

.auth-card h1 {
    font-size: clamp(2rem, 3.2vw, 2.6rem)
}

.form {
    display: grid;
    gap: 18px;
    margin-top: 22px
}

.form-grid {
    display: grid;
    gap: 18px;
    grid-template-columns: 1fr 1fr
}

.field,
.field-full {
    display: grid;
    gap: 8px
}

.field-full {
    grid-column: 1/-1
}

label {
    font-size: .94rem;
    color: var(--muted);
    font-weight: 700
}

input,
select {
    width: 100%;
    border: 1px solid rgba(17, 33, 29, .1);
    background: rgba(255, 255, 255, .85);
    color: var(--text);
    padding: 14px 16px;
    border-radius: 14px;
    outline: none;
    transition: .2s
}

input:focus,
select:focus {
    border-color: rgba(15, 118, 110, .45);
    box-shadow: 0 0 0 4px rgba(15, 118, 110, .08)
}

.btn {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    gap: 10px;
    border: 0;
    border-radius: 999px;
    padding: 16px 22px;
    font-weight: 700;
    cursor: pointer;
    transition: transform .2s, box-shadow .2s;
    width: 100%
}

.btn:hover {
    transform: translateY(-2px)
}

.btn-primary {
    background: linear-gradient(135deg, var(--primary) 0%, #14b8a6 100%);
    color: #fff;
    box-shadow: 0 18px 36px rgba(15, 118, 110, .25)
}

.foot-note {
    text-align: center;
    color: var(--muted);
    font-size: .92rem;
    margin-top: 6px
}

.foot-note a {
    color: var(--primary-strong);
    font-weight: 700
}

@media (max-width:980px) {
    .auth-wrap {
        grid-template-columns: 1fr
    }

    .form-grid {
        grid-template-columns: 1fr
    }
}

@media (max-width:680px) {

    .auth-side,
    .auth-card {
        padding: 26px
    }
}