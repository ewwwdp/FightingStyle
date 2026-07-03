# Fighting Style Calculation

## Category Mapping

Kimarite are grouped into 5 categories matching sumodb's classification:

| Category | sumodb class | Global % |
|----------|-------------|----------|
| Pushing | 1 (Push) | 31.95% |
| Grappling | 2 (Grapple) | 31.11% |
| Throwing | 3 (Belt) | 13.99% |
| Unbalancing | 4 (Unbalance) | 14.94% |
| Exotic | 5 (Leg) + weird shit | 1.40% |

Non-techniques (fusen, hansoku, isamiashi, tsukihiza, tsukite, koshikudake, fumidashi) are excluded.

See `kimarite_categories.csv` for the full per-kimarite mapping.

## Formula

For each rikishi:

1. **Fetch** wins from `https://sumodb.sumogames.de/Rikishi_kim.aspx?r={id}`
2. **Parse** the first `ro_left` table (wins)
3. **Exclude** non-techniques (fusen, etc.)
4. **Sum** win counts into each of the 5 categories
5. **Total** = sum of all category wins (excluded removed)
6. **Per category:**  
   `pct = category_wins / total * 100`  
   `score = round(pct / global_pct * 4, 1)`  
   `clamp(0, 10)`
7. **Label** = category with highest score

Global percentages are computed from sumodb's overall rates across all sumo history.

## Example

Kirishima (id 12231):
- pushing: 98 wins / 462 total = 21.21% → 21.21 / 31.95 * 4 = **2.7**
- unbalancing: 88 / 462 = 19.05% → 19.05 / 14.94 * 4 = **5.1**
- grappling: 154 / 462 = 33.33% → 33.33 / 31.11 * 4 = **4.3**
- throwing: 107 / 462 = 23.16% → 23.16 / 13.99 * 4 = **6.6**
- exotic: 15 / 462 = 3.25% → 3.25 / 1.40 * 4 = **9.3**
- label: **Exotic** (highest score)
