const translations = {
    ro: {
        nav_home: "Acasa",
        nav_tasks: "Activitati",
        nav_notes: "Notite",
        nav_calendar: "Calendar",
        nav_archive: "Arhiva",
        nav_privacy: "Confidentialitate",

        tasks_title: "Activitati",
        tasks_add: "+ Adauga task",
        edit: "Editeaza",
        delete: "Sterge",

        notes_title: "Notite",
        notes_add: "+ Adauga notita",
        notes_create_title: "Creeaza notita",
        notes_edit_title: "Editeaza notita",
        notes_delete_title: "Sterge notita",
        notes_delete_confirm: "Sigur doresti sa stergi aceasta notita?",
        notes_title_label: "Titlu",
        notes_content_label: "Continut",
        notes_add: "+ Adauga notita",

        day_mon: "Lun",
        day_tue: "Mar",
        day_wed: "Mie",
        day_thu: "Joi",
        day_fri: "Vin",
        day_sat: "Sam",
        day_sun: "Dum",

        archive_title: "📦 Arhiva — Evenimente trecute",
        archive_empty: "Nu exista evenimente in arhiva.",
        delete_permanent: "Sterge definitiv",

        calendar_add_event: "Adauga eveniment",
        event_title: "Titlu",
        event_description: "Descriere",
        event_start_time: "Ora inceput",
        event_end_time: "Ora sfarsit",
        save: "Salveaza",
        cancel: "Renunta",



    },
    en: {
        nav_home: "Home",
        nav_tasks: "Tasks",
        nav_notes: "Notes",
        nav_calendar: "Calendar",
        nav_archive: "Archive",
        nav_privacy: "Privacy",

        tasks_title: "Tasks",
        tasks_add: "+ Add Task",
        edit: "Edit",
        delete: "Delete",

        notes_title: "Notes",
        notes_add: "+ Add note",
        notes_create_title: "Create note",
        notes_edit_title: "Edit note",
        notes_delete_title: "Delete note",
        notes_delete_confirm: "Are you sure you want to delete this note?",
        notes_title_label: "Title",
        notes_content_label: "Content",
        notes_add: "+ Add note",

        day_mon: "Mon",
        day_tue: "Tue",
        day_wed: "Wed",
        day_thu: "Thu",
        day_fri: "Fri",
        day_sat: "Sat",
        day_sun: "Sun",

        archive_title: "📦 Archive — Past Events",
        archive_empty: "Nothing in archive yet.",
        delete_permanent: "Delete permanently",

        calendar_add_event: "Add Event",
        event_title: "Title",
        event_description: "Description",
        event_start_time: "Start Time",
        event_end_time: "End Time",
        save: "Save",
        cancel: "Cancel",


    }
};

const currentLang = localStorage.getItem("lang") || "ro";

function applyLanguage(lang) {
    document.querySelectorAll("[data-i18n]").forEach(el => {
        const key = el.dataset.i18n;
        if (translations[lang][key]) {
            el.textContent = translations[lang][key];
        }
    });

    document.getElementById("lang-ro")?.classList.toggle("active", lang === "ro");
    document.getElementById("lang-en")?.classList.toggle("active", lang === "en");
}

// rulează DIRECT (defer se ocupă de timing)
applyLanguage(currentLang);

// butoane limbă
document.getElementById("lang-ro")?.addEventListener("click", () => {
    localStorage.setItem("lang", "ro");
    applyLanguage("ro");
});

document.getElementById("lang-en")?.addEventListener("click", () => {
    localStorage.setItem("lang", "en");
    applyLanguage("en");
});
