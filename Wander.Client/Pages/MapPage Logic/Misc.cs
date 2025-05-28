using Microsoft.JSInterop;
using NetTopologySuite.IO;
using Wander.Client.Classes;
using Wander.Shared.Models;
using NetTopologySuite.Geometries;

#nullable disable

namespace Wander.Client.Pages
{
    // Functions here should be called from within the JSInterops file
    // Effectively handles any map events
    public partial class MapPage
    {
        private bool helpVisible = false;

        private void ShowHelp()
        {
            helpVisible = true;
        }

        private HashSet<int> expandedTrails = new();
        private HashSet<int> renamingTrails = new();
        private HashSet<int> deletingTrails = new();
        private HashSet<int> editingTrails = new();
        private Dictionary<int, string> renameInputs = new();

        private void ToggleTrailDropdown(int trailId)
        {
            if (!expandedTrails.Add(trailId))
            {
                expandedTrails.Remove(trailId);
                renamingTrails.Remove(trailId);
                deletingTrails.Remove(trailId);
            }
        }

        private bool IsExpanded(int trailId) => expandedTrails.Contains(trailId);
        private bool IsRenaming(int trailId) => renamingTrails.Contains(trailId);
        private bool IsDeleting(int trailId) => deletingTrails.Contains(trailId);
        private bool IsEditing(int trailId) => editingTrails.Contains(trailId);

        private void ToggleEdit(int trailid)
        {
            if (editingTrails.Contains(trailid))
            {
                editingTrails.Remove(trailid);
            }
            else
            {
                EditTrail(trailid);
                editingTrails.Add(trailid);
            }

            deletingTrails.Remove(trailid);
            renamingTrails.Remove(trailid);
        }

        private void ToggleRename(int trailid)
        {
            if (!renameInputs.ContainsKey(trailid))
                renameInputs[trailid] = usersTrails.FirstOrDefault(t => t.TrailID == trailid)?.TrailName ?? "";

            if (!renamingTrails.Add(trailid))
            {
                renamingTrails.Remove(trailid);
            }

            editingTrails.Remove(trailid);
            deletingTrails.Remove(trailid);
        }

        private void ToggleDelete(int trailid)
        {
            if (!deletingTrails.Add(trailid))
            {
                deletingTrails.Remove(trailid);
            }

            editingTrails.Remove(trailid);
            renamingTrails.Remove(trailid);
        }
    }
}