using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace NotesApp
{
    public class NoteManager
    {
        private const string FileName = "notes.json";

        public BindingList<Note> Notes { get; private set; } = new BindingList<Note>();

        public NoteManager()
        {
            Load();
        }

        public void Add(Note note)
        {
            note.Id = Guid.NewGuid();
            note.Created = DateTime.Now;
            note.Modified = DateTime.Now;
            Notes.Add(note);
        }

        public void Update(Note note)
        {
            var existing = Notes.FirstOrDefault(n => n.Id == note.Id);
            if (existing != null)
            {
                existing.Title = note.Title;
                existing.Content = note.Content;
                existing.Category = note.Category;
                existing.Modified = DateTime.Now;
            }
        }

        public void Delete(Guid id)
        {
            var note = Notes.FirstOrDefault(n => n.Id == id);
            if (note != null)
                Notes.Remove(note);
        }

        public void Save()
        {
            var json = JsonSerializer.Serialize(Notes.ToList(), new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FileName, json);
        }

        public void Load()
        {
            if (!File.Exists(FileName)) return;

            try
            {
                var json = File.ReadAllText(FileName);
                var list = JsonSerializer.Deserialize<List<Note>>(json);

                if (list != null)
                    Notes = new BindingList<Note>(list);
            }
            catch
            {
                Notes = new BindingList<Note>(); // пустой если файл битый
            }
        }
    }
}
