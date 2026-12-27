#ifndef INT_HASH_01_INCLUDED
#define INT_HASH_01_INCLUDED

// ==========================================
// 1. 단일 정수 시드 -> 0.0 ~ 1.0 변환
// ==========================================
void IntHash01_float(float Seed, out float Out)
{
    uint state = (uint)(int)Seed * 747796405u + 2891336453u;
    uint word = ((state >> ((state >> 28u) + 4u)) ^ state) * 277803737u;
    word = (word >> 22u) ^ word;

    Out = (float)(word & 0x00FFFFFFu) / 16777216.0;
}

void IntHash01_half(half Seed, out half Out)
{
    float res;
    IntHash01_float((float)Seed, res);
    Out = (half)res;
}

// ==========================================
// 2. 2D 그리드 좌표(CellID) + 시드 -> 0.0 ~ 1.0 변환
// ==========================================
void GridHash01_float(float2 CellID, float Seed, out float Out)
{
    uint x = (uint)(int)CellID.x;
    uint y = (uint)(int)CellID.y;
    uint s = (uint)(int)Seed;

    uint state = x * 374761393u + y * 668265263u + s * 1442695041u;
    state = (state ^ (state >> 13u)) * 1274126177u;
    state = state ^ (state >> 16u);

    Out = (float)(state & 0x00FFFFFFu) / 16777216.0;
}

void GridHash01_half(half2 CellID, half Seed, out half Out)
{
    float res;
    GridHash01_float(float2(CellID), (float)Seed, res);
    Out = (half)res;
}

#endif
