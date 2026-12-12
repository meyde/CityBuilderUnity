using UnityEngine;
// Un commerce : des emplois, et un revenu qui dépend des clients (les maisons autour) et des employés.
public class Shop : Building
{
    [Header("Clients")]
    [Tooltip("Distance (en cases) jusqu'à laquelle une maison compte comme cliente")]
    [SerializeField] private int _customerRadius = 4;
    [Tooltip("Nombre de maisons clientes pour gagner le revenu complet")]
    [SerializeField] private int _housesForFullIncome = 4;
    public override int GetJobs()
    {
        if (!IsConnectedToRoad())
        {
            return 0;
        }
        return GetData().GetJobs();
    }
    public override int ComputeIncome(GameManager gameManager)
    {
        if (!IsConnectedToRoad())
        {
            return base.ComputeIncome(gameManager);
        }
        // "(float)" : sans ça, 3 / 4 donnerait 0 (division entre deux int)
        float customerRatio = Mathf.Min(1f, (float)CountHousesAround() / _housesForFullIncome);
        float income = GetData().GetIncome() * customerRatio * gameManager.GetWorkerRatio();
        return Mathf.RoundToInt(income) + base.ComputeIncome(gameManager);
    }
    private int CountHousesAround()
    {
        int count = 0;
        for (int x = -_customerRadius; x <= _customerRadius; x++)
        {
            for (int y = -_customerRadius; y <= _customerRadius; y++)
            {
                Vector2Int cell = GetCell() + new Vector2Int(x, y);
                if (GetGrid().GetBuilding(cell) is House)
                {
                    count++;
                }
            }
        }
        return count;
    }
}
