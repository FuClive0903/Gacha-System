using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;
using System;
using UnityEngine;

public class GachaSystem : MonoBehaviour
{
    private enum Rarity
    {
        SSR,
        SR,
        R
    }
    private class GachaCharacter
    {
        public string Name;
        public Rarity Rarity;
        public bool IsUp;

        public GachaCharacter(string name, Rarity rarity, bool isUp=false)
        {
            Name = name;
            Rarity = rarity;
            IsUp = isUp;
        }
    }
    [Header("Rate")]
    [SerializeField] private float ssrRate = 0.01f;
    [SerializeField] private float srRate = 0.1f;
    [Header("Pity")]
    [SerializeField] private int ssrPityLimit = 90;
    [SerializeField] private int srPityLimit = 10;
    [Header("Input")]
    [SerializeField] private InputActionAsset gachaInputAction;
    private InputAction drawOneAction;
    private InputAction drawTenAction;

    private int ssrCounter=0;
    private int srCounter=0;
    private bool guaranteedUpSSR = false;

    private List<GachaCharacter> upSSRPool = new List<GachaCharacter>();
    private List<GachaCharacter> normalSSRPool = new List<GachaCharacter>();
    private List<GachaCharacter> srPool = new List<GachaCharacter>();
    private List<GachaCharacter> rPool = new List<GachaCharacter>();

    private void Awake()
    {
        InitPools();
        InputActionMap gachaMap = gachaInputAction.FindActionMap("Gacha");

        drawOneAction = gachaMap.FindAction("draw_one");
        drawTenAction = gachaMap.FindAction("draw_ten");
    }
    private void OnEnable()
    {
        drawOneAction.performed += OnDrawOne;
        drawTenAction.performed += OnDrawTen;

        drawOneAction.Enable();
        drawTenAction.Enable();
    }

    private void OnDisable()
    {
        drawOneAction.performed -= OnDrawOne;
        drawTenAction.performed -= OnDrawTen;

        drawOneAction.Disable();
        drawTenAction.Disable();
    }
    private void InitPools()
    {
        upSSRPool.Add(new GachaCharacter("限定SSR：星焰騎士", Rarity.SSR, true));

        normalSSRPool.Add(new GachaCharacter("常駐SSR：白銀劍聖", Rarity.SSR));
        normalSSRPool.Add(new GachaCharacter("常駐SSR：深淵法師", Rarity.SSR));
        normalSSRPool.Add(new GachaCharacter("常駐SSR：雷鳴槍手", Rarity.SSR));

        srPool.Add(new GachaCharacter("SR：火焰弓手", Rarity.SR));
        srPool.Add(new GachaCharacter("SR：冰霜牧師", Rarity.SR));
        srPool.Add(new GachaCharacter("SR：重甲戰士", Rarity.SR));

        rPool.Add(new GachaCharacter("R：見習劍士", Rarity.R));
        rPool.Add(new GachaCharacter("R：森林弓兵", Rarity.R));
        rPool.Add(new GachaCharacter("R：新手法師", Rarity.R));
        rPool.Add(new GachaCharacter("R：普通盾兵", Rarity.R));
    }
    public void OnDrawOne(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        DrawOne();
    }

    public void OnDrawTen(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        DrawTen();
    }
    private void DrawTen()
    {
        Debug.Log("========== 十連抽開始 ==========");

        for (int i = 1; i <= 10; i++)
        {
            Debug.Log($"第 {i} 抽：");
            DrawOne();
        }

        Debug.Log("========== 十連抽結束 ==========");
    }
    private void DrawOne()
    {
        ssrCounter++;
        srCounter++;

        Rarity rarity = RollRarity();
        GachaCharacter result = RollCharacter(rarity);

        if (rarity == Rarity.SSR)
        {
            ssrCounter = 0;
            srCounter = 0;
        }
        else if (rarity == Rarity.SR)
        {
            srCounter = 0;
        }

        Debug.Log(GetResultText(result));
        Debug.Log($"目前 SSR 保底：{ssrCounter}/{ssrPityLimit}，SR 保底：{srCounter}/{srPityLimit}，下次SSR必UP：{guaranteedUpSSR}");
    }
    private Rarity RollRarity()
    {
        // 90 抽必出 SSR
        if (ssrCounter >= ssrPityLimit)
        {
            return Rarity.SSR;
        }

        // 10 抽內至少 SR
        if (srCounter >= srPityLimit)
        {
            return Rarity.SR;
        }

        float randomValue = Random.value; // 0.0 ~ 1.0

        if (randomValue < ssrRate)
        {
            return Rarity.SSR;
        }

        if (randomValue < ssrRate + srRate)
        {
            return Rarity.SR;
        }

        return Rarity.R;
    }
    private string GetResultText(GachaCharacter character)
    {
        if (character.Rarity == Rarity.SSR)
        {
            if (character.IsUp)
            {
                return $"恭喜！抽到【UP SSR】{character.Name}";
            }

            return $"歪了。抽到【常駐 SSR】{character.Name}";
        }

        return $"抽到【{character.Rarity}】{character.Name}";
    }
    private GachaCharacter GetRandomCharacter(List<GachaCharacter> pool)
    {
        int index = Random.Range(0, pool.Count);
        return pool[index];
    }
    private GachaCharacter RollCharacter(Rarity rarity)
    {
        if (rarity == Rarity.SSR)
        {
            return RollSSRCharacter();
        }

        if (rarity == Rarity.SR)
        {
            return GetRandomCharacter(srPool);
        }

        return GetRandomCharacter(rPool);
    }
    private GachaCharacter RollSSRCharacter()
    {
        if (guaranteedUpSSR)
        {
            guaranteedUpSSR = false;
            return GetRandomCharacter(upSSRPool);
        }

        bool isUp = Random.value < 0.5f;

        if (isUp)
        {
            return GetRandomCharacter(upSSRPool);
        }
        else
        {
            guaranteedUpSSR = true;
            return GetRandomCharacter(normalSSRPool);
        }
    }
}
