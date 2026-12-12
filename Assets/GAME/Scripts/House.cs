using UnityEngine;
// Une maison : des habitants qui paient des impôts.
public class House : Building
{
    // Sans route, personne ne peut emménager
    public override int GetResidents()
    {
        if (!IsConnectedToRoad())
        {
            return 0;
        }
        return GetData().GetResidents();
    }
    // Les impôts des habitants, moins l'entretien calculé par Building ("base")
    public override int ComputeIncome(GameManager gameManager)
    {
        int taxes = GetResidents() * GetData().GetIncome();
        return taxes + base.ComputeIncome(gameManager);
    }
}
