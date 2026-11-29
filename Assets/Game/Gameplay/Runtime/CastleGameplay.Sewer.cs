using TwinEdge.Levels;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    public sealed partial class CastleGameplay
    {
        SewerLayoutV3 sewerRenewal;
        Transform renewalPanel;
        int firstRenewalStation = int.MaxValue;

        internal bool SewerRouteOpen => sewerRenewal && renewalPanel && renewalPanel.gameObject.activeSelf && SewerOpen;

        internal void BindSewerRenewal(SewerLayoutV3 sewer)
        {
            if (!ready || !sewer || sewerRenewal == sewer && renewalPanel) return;
            sewerRenewal = sewer;
            renewalPanel = Group(layout, "Isolated sewer glyph stations");
            renewalPanel.position = sewer.panel.position;
            firstRenewalStation = stations.Count;
            for (int glyph = 0; glyph < Glyphs.Length; glyph++)
                BuildSewerPad(renewalPanel, glyph, new Vector3((glyph - 1) * 2.15f, .3f, -1.7f), renewalCaps, renewalPlates);
            var clear = Station(renewalPanel, Action.ClearSewer, -1, Stages, 0,
                new Vector3(-4.45f, .9f, -1.7f), "E: clear your sewer entry");
            Label(clear.transform, "CLEAR", Vector3.up * .72f, 0);
            renewalPanel.gameObject.SetActive(false);
        }

        internal void SetSewerCommissioned(bool value)
        {
            if (!renewalPanel) return;
            SetActive(renewalPanel.gameObject, value);
            UpdateSewerGates();
        }

        void UpdateSewerGates()
        {
            if (!sewerRenewal) return;
            bool locked = !IsSpawned || !Returning || !SewerRouteOpen;
            foreach (var gate in sewerRenewal.gates) SetActive(gate.gameObject, locked);
        }

        bool IsRenewalStation(CastleStation station) => station.Id >= firstRenewalStation;

        bool NearRenewalPanel(Vector3 feet) => renewalPanel && renewalPanel.gameObject.activeSelf &&
            Mathf.Abs(feet.y - renewalPanel.position.y) <= 2 &&
            Mathf.Abs(feet.x - renewalPanel.position.x) < 7 &&
            Mathf.Abs(feet.z - renewalPanel.position.z) < 3;
    }
}
