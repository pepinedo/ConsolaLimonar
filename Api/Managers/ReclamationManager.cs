using Data;
using Data.Models;

namespace Api.Managers;

public class ReclamationManager(DataContext db)
{
    public List<Reclamation> GetAllReclamations()
    {
        var reclamations = db.Reclamations.ToList();
        return reclamations;
    }

    public Reclamation CreateReclamation(Reclamation reclamation)
    {
        db.Reclamations.Add(reclamation);
        db.SaveChanges();
        return reclamation;
    }
}
