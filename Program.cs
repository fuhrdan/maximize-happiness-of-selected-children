//*****************************************************************************
//** 3075. Maximize Happiness of Selected Children                  leetcode **
//*****************************************************************************
//** We sort their smiles from highest to low,                               **
//** Each chosen joy fades those left below.                                 **
//** Subtract each turn, let zero be the floor,                              **
//** Greed finds the sum, there’s no need for more.                          **
//*****************************************************************************

static int cmpDesc(const void* a, const void* b)
{
    int x = *(const int*)a;
    int y = *(const int*)b;
    return (y > x) - (y < x);
}

long long maximumHappinessSum(int* happiness, int happinessSize, int k)
{
    qsort(happiness, happinessSize, sizeof(int), cmpDesc);

    long long sum = 0;

    for (int i = 0; i < k; i++)
    {
        int val = happiness[i] - i;
        if (val <= 0)
        {
            break;
        }
        sum += val;
    }

    return sum;
}