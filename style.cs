:root{
  --emerald:#0E3B32; --emerald-2:#165446; --jade:#2E8B6E;
  --gold:#D4A94A; --gold-2:#F0CF86; --lacquer:#8E2A1E;
  --bg:#FBF5E6; --surface:#FFFFFF; --ink:#23201A; --muted:#645D4C; --line:#E8DDBF;
  --serif:"Cormorant Garamond",Georgia,"Times New Roman",serif;
  --sans:"Manrope",system-ui,-apple-system,"Segoe UI",Roboto,Arial,sans-serif;
  box-sizing:border-box; padding-top:env(safe-area-inset-top,0px); padding-bottom:env(safe-area-inset-bottom,0px);
}
@media (prefers-color-scheme: dark){
  :root:not([data-theme="light"]){--bg:#101A17;--surface:#17251F;--ink:#F3EBD5;--muted:#B9B096;--line:#2B3D35}
}
:root[data-theme="dark"]{--bg:#101A17;--surface:#17251F;--ink:#F3EBD5;--muted:#B9B096;--line:#2B3D35}
*,*::before,*::after{box-sizing:border-box}
html{scroll-behavior:smooth;scroll-padding-top:calc(76px + env(safe-area-inset-top,0px))}
body{margin:0;background:var(--bg);color:var(--ink);font:400 1.0625rem/1.65 var(--sans);-webkit-font-smoothing:antialiased}
body::before{content:"";position:fixed;inset:0 0 auto;height:env(safe-area-inset-top,0px);background:var(--emerald);z-index:60}
img,svg{max-width:100%}
a{color:inherit}
:focus-visible{outline:3px solid var(--gold);outline-offset:3px}
h1,h2,h3{font-family:var(--serif);line-height:1.1;margin:0;font-weight:700}
h2{font-size:clamp(2.1rem,5vw,3.2rem);color:var(--emerald)}
@media (prefers-color-scheme: dark){:root:not([data-theme="light"]) h2{color:var(--gold-2)}}
:root[data-theme="dark"] h2{color:var(--gold-2)}
.wrap{width:min(1120px,100% - 40px);margin-inline:auto}
section{padding:clamp(64px,9vw,112px) 0}
.lead{max-width:60ch;color:var(--muted)}
.head{margin-bottom:44px}
.head p{margin:14px 0 0}

/* Header */
header{position:sticky;top:env(safe-area-inset-top,0px);z-index:50;background:rgba(14,59,50,.94);backdrop-filter:blur(10px);-webkit-backdrop-filter:blur(10px);border-bottom:1px solid rgba(212,169,74,.35)}
.bar{display:flex;align-items:center;justify-content:space-between;height:68px}
.logo{font-family:var(--serif);font-size:1.55rem;font-weight:700;color:var(--gold-2);text-decoration:none;display:flex;align-items:center;gap:10px}
.brand-mark{display:block;width:40px;height:40px;flex:none;border:1px solid var(--gold-2);border-radius:50%;background:var(--gold);object-fit:cover;mix-blend-mode:screen}
nav ul{display:flex;gap:28px;list-style:none;margin:0;padding:0}
nav a{color:#EFE6CC;text-decoration:none;font-size:.95rem;font-weight:500;position:relative;padding:6px 0}
nav a::after{content:"";position:absolute;left:0;bottom:0;height:2px;width:100%;background:var(--gold);transform:scaleX(0);transform-origin:left;transition:transform .3s}
nav a:hover::after{transform:scaleX(1)}
.burger{display:none;background:none;border:1px solid rgba(240,207,134,.5);color:var(--gold-2);border-radius:10px;width:44px;height:44px;font-size:1.3rem;cursor:pointer}

/* Buttons */
.btn{display:inline-block;padding:15px 30px;border-radius:999px;font-weight:700;text-decoration:none;background:var(--gold);color:var(--emerald);border:2px solid var(--gold);transition:transform .25s,box-shadow .25s,background .25s}
.btn:hover{transform:translateY(-3px);box-shadow:0 12px 26px rgba(212,169,74,.4);background:var(--gold-2)}
.btn.ghost{background:transparent;color:var(--gold-2)}
.btn.ghost:hover{background:rgba(240,207,134,.12);box-shadow:none}

/* Hero */
.hero{background-image:linear-gradient(rgba(14,59,50,.62),rgba(14,59,50,.62)),url("images/back_ground_main_p.jpg");background-size:cover;background-position:center;background-repeat:no-repeat;color:#F6EEDA;padding:clamp(72px,12vw,140px) 0;overflow:hidden}
.hero .wrap{display:grid;grid-template-columns:1.2fr .8fr;gap:48px;align-items:center}
.hero h1{font-size:clamp(2.8rem,8vw,5.6rem);color:var(--gold-2)}
.hero p{font-size:1.2rem;max-width:46ch;margin:22px 0 34px;color:#E3DAC0}
.cta{display:flex;flex-wrap:wrap;gap:14px}
.seal{position:relative;width:min(340px,80vw);aspect-ratio:1;margin-inline:auto;display:grid;place-items:center}
.seal::before{content:"";position:absolute;inset:0;border-radius:50%;border:2px dashed var(--gold);animation:spin 40s linear infinite}
.seal::after{content:"";position:absolute;inset:26px;border-radius:50%;border:1px solid rgba(240,207,134,.5)}
.seal-mark{display:block;width:90%;aspect-ratio:1;border:2px solid var(--gold-2);border-radius:50%;background:radial-gradient(circle at 30% 25%,var(--gold-2),var(--gold) 60%,#A87F2B);box-shadow:0 20px 50px rgba(0,0,0,.4);object-fit:cover;object-position:center 58%;mix-blend-mode:screen}
@keyframes spin{to{transform:rotate(360deg)}}

/* About */
.about{background-image:linear-gradient(rgba(251,245,230,.42),rgba(251,245,230,.42)),url("images/back_ground_history.jpg");background-size:cover;background-position:center}
.about .wrap{display:grid;grid-template-columns:1fr 1fr;gap:56px;align-items:start}
.about p{color:var(--muted);margin:0 0 16px}
.facts{display:grid;gap:14px}
.fact{background:var(--surface);border:1px solid var(--line);border-left:5px solid var(--jade);border-radius:14px;padding:18px 22px;transition:transform .3s,box-shadow .3s}
.fact:hover{transform:translateX(6px);box-shadow:0 10px 26px rgba(14,59,50,.12)}
.fact strong{font-family:var(--serif);font-size:1.5rem;color:var(--lacquer);display:block}
@media (prefers-color-scheme: dark){:root:not([data-theme="light"]) .fact strong{color:var(--gold)}}
:root[data-theme="dark"] .fact strong{color:var(--gold)}

/* Menu */
.menu{background-image:linear-gradient(rgba(251,245,230,.48),rgba(251,245,230,.48)),url("images/back_ground_menu_bonus.jpg");background-size:cover;background-position:center}
.grid{display:grid;grid-template-columns:repeat(3,1fr);gap:24px}
.dish{background:var(--surface);border:1px solid var(--line);border-radius:20px;padding:26px;transition:transform .35s,box-shadow .35s,border-color .35s}
.dish:hover{transform:translateY(-8px);box-shadow:0 22px 40px rgba(14,59,50,.16);border-color:var(--gold)}
.dish-image{display:block;width:100%;height:200px;object-fit:cover;border-radius:14px;margin-bottom:18px}
.dish h3{font-size:1.6rem;margin-bottom:8px}
.dish p{margin:0 0 16px;color:var(--muted);font-size:.97rem}
.price{font-weight:700;color:var(--lacquer)}
@media (prefers-color-scheme: dark){:root:not([data-theme="light"]) .price{color:var(--gold)}}
:root[data-theme="dark"] .price{color:var(--gold)}

/* Promos */
.promos{background-image:linear-gradient(rgba(14,59,50,.78),rgba(14,59,50,.78)),url("images/back_ground_main_p.jpg");background-size:cover;background-position:center;color:#F6EEDA}
.promos h2{color:var(--gold-2)}
.promos .lead{color:#CFE0D8}
.promo{border:1px solid rgba(240,207,134,.4);border-radius:20px;padding:30px;background:rgba(255,255,255,.04);transition:transform .35s,background .35s}
.promo:hover{transform:translateY(-6px) rotate(-.6deg);background:rgba(240,207,134,.1)}
.promo .big{font-family:var(--serif);font-size:3.2rem;color:var(--gold);line-height:1}
.promo h3{font-size:1.5rem;margin:12px 0 8px;color:#fff}
.promo p{margin:0;color:#D8E4DD;font-size:.97rem}
.promo small{display:block;margin-top:14px;color:var(--gold-2)}

/* Loyalty */
#loyalty{background-image:linear-gradient(rgba(251,245,230,.48),rgba(251,245,230,.48)),url("images/back_ground_menu_bonus.jpg");background-size:cover;background-position:center}
.tiers{display:grid;grid-template-columns:repeat(3,1fr);gap:24px;margin-bottom:36px}
.tier{background:var(--surface);border:1px solid var(--line);border-top:6px solid var(--c);border-radius:18px;padding:28px;transition:transform .3s,box-shadow .3s}
.tier:hover{transform:translateY(-6px);box-shadow:0 18px 34px rgba(14,59,50,.14)}
.tier-image{display:block;width:100%;height:150px;object-fit:cover;border-radius:12px;margin-bottom:16px}
.tier h3{font-size:1.7rem}
.tier .pct{font-family:var(--serif);font-size:2.6rem;color:var(--c);font-weight:700;display:block;margin:6px 0}
.tier p{margin:0;color:var(--muted);font-size:.97rem}
.rules{background:var(--surface);border:1px dashed var(--gold);border-radius:18px;padding:26px 30px}
.rules h3{font-size:1.5rem;margin-bottom:12px}
.rules ul{margin:0;padding-left:20px;color:var(--muted)}
.rules li{margin:6px 0}

/* Contacts */
.contacts{background-image:linear-gradient(rgba(251,245,230,.42),rgba(251,245,230,.42)),url("images/back_ground_history.jpg");background-size:cover;background-position:center}
.contacts .wrap{display:grid;grid-template-columns:1fr 1fr;gap:40px}
.card{background:var(--surface);border:1px solid var(--line);border-radius:20px;padding:30px}
.card h3{font-size:1.6rem;margin-bottom:14px}
.card dl{margin:0;display:grid;grid-template-columns:auto 1fr;gap:8px 22px}
.card dt{color:var(--muted)}
.card dd{margin:0;font-weight:500}
.card p{margin:0 0 10px}
.card a{color:var(--jade);font-weight:700;text-decoration:none;border-bottom:2px solid transparent;transition:border-color .2s}
.card a:hover{border-color:var(--jade)}

footer{background:var(--emerald);color:#CFE0D8;text-align:center;padding:30px 20px calc(30px + env(safe-area-inset-bottom,0px));font-size:.92rem}
footer b{color:var(--gold-2);font-family:var(--serif);font-size:1.2rem}

@media (max-width:900px){
  .hero .wrap,.about .wrap,.contacts .wrap{grid-template-columns:1fr}
  .grid,.tiers{grid-template-columns:1fr 1fr}
  .seal{order:-1;width:min(240px,60vw)}
}
@media (max-width:720px){
  .burger{display:block}
  nav{position:absolute;left:0;right:0;top:100%;background:var(--emerald);max-height:0;overflow:hidden;transition:max-height .4s}
  nav.open{max-height:420px;border-bottom:1px solid rgba(212,169,74,.35)}
  nav ul{flex-direction:column;gap:0;padding:8px 20px 16px}
  nav a{display:block;padding:14px 0;font-size:1.05rem}
  .grid,.tiers{grid-template-columns:1fr}
}
@media (prefers-reduced-motion:reduce){
  html{scroll-behavior:auto}
  *,*::before,*::after{animation:none!important;transition:none!important}
}

/* Метка для проверки автодеплоя (Упражнение 4) */
.ci-badge{display:block;margin-top:22px;font-family:var(--sans);font-size:clamp(1.3rem,3.5vw,2rem);font-weight:800;color:#fff;text-decoration:underline;text-decoration-color:var(--gold);text-decoration-thickness:4px;text-underline-offset:8px}
