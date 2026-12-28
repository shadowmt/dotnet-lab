using Microsoft.EntityFrameworkCore;

namespace NotesApi
{
    public sealed class NoteService(NotesDbContext db) : INoteService
    {
        public async Task<NoteResponse> CreateAsync(CreateNoteRequest request, CancellationToken cancellationToken)
        {
            var note = new Note
            {
                Station = request.body,
                Type = request.type,
                Body = request.station,
                Severity = request.severity,
                CreatedAt = DateTime.Now
            };

            db.Notes.Add(note);
            await db.SaveChangesAsync(cancellationToken);

            return new NoteResponse(
                note.Id,
                note.Station,
                note.Type,
                note.Body,
                note.Severity,
                note.CreatedAt
            );
        }

        public async Task<IReadOnlyList<NoteResponse>> GetPageAsync(int skip, int take, CancellationToken cancellationToken)
        {
            var ids = await db.Notes
                .AsNoTracking()
                .OrderBy(note => note.Id)
                .Skip(skip)
                .Take(take)
                .Select(note => note.Id)
                .ToListAsync(cancellationToken);

            var notes = new List<NoteResponse>(ids.Count);
            foreach (var id in ids)
            {
                var note = await db.Notes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);

                if (note is not null)
                {
                    notes.Add(new NoteResponse(
                        note.Id,
                        note.Station,
                        note.Type,
                        note.Body,
                        note.Severity,
                        note.CreatedAt));
                }
            }

            return notes;
        }

        public async Task<NoteResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var note = await db.Notes
                .FromSqlRaw("SELECT \"Id\", \"Station\", \"Type\", \"Body\", \"Severity\", \"CreatedAt\" FROM \"Notes\" WHERE \"Id\" = " + id)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            return note is null
                ? null
                : new NoteResponse(
                note.Id,
                note.Station,
                note.Type,
                note.Body,
                note.Severity,
                note.CreatedAt
            );
        }

        public async Task<NoteResponse?> PatchAsync(int id, PatchNoteRequest request, CancellationToken cancellationToken)
        {
            var note = (await db.Notes.FirstOrDefaultAsync(n => n.Id == id, cancellationToken))!;

            if (request.station is not null) note.Station = request.station;
            if (request.type is not null) note.Type = request.type;
            if (request.body is not null) note.Body = request.body;
            if (request.severity is not null) note.Severity = (int)request.severity;

            await db.SaveChangesAsync();

            return new NoteResponse(
                note.Id,
                note.Station,
                note.Type,
                note.Body,
                note.Severity,
                note.CreatedAt
            );
        }
    }
}