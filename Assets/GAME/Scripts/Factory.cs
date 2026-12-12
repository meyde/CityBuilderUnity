using UnityEngine;
// Une usine : beaucoup d'emplois et un bon revenu, mais sa pollution empêche les maisons proches de grandir
// (c'est la maison qui vérifie, dans House.IsNearFactory).
public class Factory : Building
{
    public override int GetJobs()
    {
        if (!IsConnectedToRoad())
        {
            return 0;
        }
        return GetData().GetJobs();
    }
    // L'usine tourne à plein seulement si tous ses postes sont occupés
    public override int ComputeIncome(GameManager gameManager)
    {
        if (!IsConnectedToRoad())
        {
            return base.ComputeIncome(gameManager);
        }
        float income = GetData().GetIncome() * gameManager.GetWorkerRatio();
        return Mathf.RoundToInt(income) + base.ComputeIncome(gameManager);
    }
}