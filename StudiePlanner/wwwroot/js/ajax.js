// AJAX: vernieuwt een deel van de pagina zonder de hele pagina te herladen.
//
// - Een formulier met data-ajax-filter="#doel" (GET) laadt het resultaat opnieuw terwijl de gebruiker typt of kiest.
// - Een formulier met data-ajax-actie="#doel" (POST) voert de actie uit en toont daarna het bijgewerkte deel.
//
// De server geeft bij zo'n aanvraag enkel dat deel terug (een partial view). Zonder JavaScript werken
// de formulieren als gewone formulieren die de hele pagina laden.
(() => {
    let volgnummer = 0;   // nummert de aanvragen: het antwoord op een oudere aanvraag wordt genegeerd
    let wachttimer;       // wacht tot de gebruiker even stopt met typen

    // Toont een melding bovenaan het bijgewerkte deel van de pagina en vervangt de vorige melding
    function toonMelding(doel, tekst, soort) {
        const melding = document.createElement('div');
        melding.className = `alert alert-${soort}`;
        melding.textContent = tekst;
        doel.querySelector(':scope > .alert')?.remove();
        doel.prepend(melding);
    }

    // Verstuurt de aanvraag en zet het antwoord (HTML) in het doel. Geeft terug of dat gelukt is.
    async function vernieuw(doel, url, opties = {}) {
        const nummer = ++volgnummer;
        doel.setAttribute('aria-busy', 'true');
        try {
            const antwoord = await fetch(url, { ...opties, headers: { 'X-Requested-With': 'XMLHttpRequest' } });

            // Is de sessie verlopen, dan antwoordt de server met 401: de pagina opnieuw laden brengt de gebruiker naar de loginpagina
            if (antwoord.status === 401) {
                location.reload();
                return false;
            }
            if (!antwoord.ok) throw new Error(antwoord.status);

            const html = await antwoord.text();
            if (nummer !== volgnummer) return false;
            doel.innerHTML = html;
            return true;
        } catch {
            if (nummer === volgnummer) toonMelding(doel, document.body.dataset.ajaxFout, 'danger');
            return false;
        } finally {
            if (nummer === volgnummer) doel.removeAttribute('aria-busy');
        }
    }

    // Laadt het resultaat van een filterformulier opnieuw, met de huidige waarden van het formulier
    async function filter(formulier) {
        const url = `${formulier.action}?${new URLSearchParams(new FormData(formulier))}`;
        if (!await vernieuw(document.querySelector(formulier.dataset.ajaxFilter), url)) return;

        // Het adres past zich aan, zodat vernieuwen of een andere taal kiezen hetzelfde resultaat toont
        history.replaceState(null, '', url);
        document.querySelectorAll('[data-huidige-pagina]').forEach(veld => veld.value = location.pathname + location.search);
    }

    // Voert een formulieractie uit en toont daarna het bijgewerkte deel van de pagina
    async function actie(formulier) {
        const doel = document.querySelector(formulier.dataset.ajaxActie);
        if (doel.hasAttribute('aria-busy')) return;

        const opties = { method: 'POST', body: new URLSearchParams(new FormData(formulier)) };
        if (await vernieuw(doel, formulier.action, opties)) toonMelding(doel, formulier.dataset.melding, 'success');
    }

    // Bij elke wijziging in een filterformulier (typen of een keuze maken) wordt het resultaat na een korte pauze vernieuwd
    document.addEventListener('input', e => {
        const formulier = e.target.closest('form[data-ajax-filter]');
        if (!formulier) return;

        clearTimeout(wachttimer);
        wachttimer = setTimeout(() => filter(formulier), 300);
    });

    document.addEventListener('submit', e => {
        const formulier = e.target;
        if (e.defaultPrevented) return; // bijvoorbeeld als de gebruiker het bevestigingsvenster annuleert

        if (formulier.matches('[data-ajax-filter]')) {
            e.preventDefault();
            clearTimeout(wachttimer);
            filter(formulier);
        } else if (formulier.matches('[data-ajax-actie]')) {
            e.preventDefault();
            actie(formulier);
        }
    });
})();
