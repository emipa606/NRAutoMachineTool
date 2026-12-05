using System;
using Verse;

namespace NR_AutoMachineTool;

public class ModExtension_AutoMachineTool : DefModExtension
{
    public readonly int tier = 1;

    public Type inputCellResolverType;

    public Type outputCellResolverType;

    public Type targetCellResolverType;

    public bool toUnderground;

    public bool underground;

    public ITargetCellResolver TargetCellResolver
    {
        get
        {
            if (targetCellResolverType == null)
            {
                return null;
            }

            if (field != null)
            {
                return field;
            }

            field = (ITargetCellResolver)Activator.CreateInstance(targetCellResolverType);
            field?.Parent = this;

            return field;
        }
    }

    public IOutputCellResolver OutputCellResolver
    {
        get
        {
            if (outputCellResolverType == null)
            {
                return null;
            }

            if (field != null)
            {
                return field;
            }

            field = (IOutputCellResolver)Activator.CreateInstance(outputCellResolverType);
            field?.Parent = this;

            return field;
        }
    }

    public IInputCellResolver InputCellResolver
    {
        get
        {
            if (inputCellResolverType == null)
            {
                return null;
            }

            if (field != null)
            {
                return field;
            }

            field = (IInputCellResolver)Activator.CreateInstance(inputCellResolverType);
            field?.Parent = this;

            return field;
        }
    }
}