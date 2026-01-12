using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.UIR.Implementation;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000311 RID: 785
	public sealed class RenderChainVEData : ValueType
	{
		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x0600295D RID: 10589 RVA: 0x000C2A90 File Offset: 0x000C0C90
		public unsafe RenderChainCommand lastClosingOrLastCommand
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 666888, RefRangeEnd = 666891, XrefRangeStart = 666888, XrefRangeEnd = 666888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChainVEData.NativeMethodInfoPtr_get_lastClosingOrLastCommand_Internal_get_RenderChainCommand_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr3) : null;
			}
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x000C2AEC File Offset: 0x000C0CEC
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 666892, RefRangeEnd = 666915, XrefRangeStart = 666891, XrefRangeEnd = 666892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AllocatesID(BMPAlloc alloc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChainVEData.NativeMethodInfoPtr_AllocatesID_Internal_Static_Boolean_BMPAlloc_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x000C2B40 File Offset: 0x000C0D40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666916, RefRangeEnd = 666917, XrefRangeStart = 666915, XrefRangeEnd = 666916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InheritsID(BMPAlloc alloc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChainVEData.NativeMethodInfoPtr_InheritsID_Internal_Static_Boolean_BMPAlloc_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x000C2B94 File Offset: 0x000C0D94
		// Note: this type is marked as 'beforefieldinit'.
		static RenderChainVEData()
		{
			Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "RenderChainVEData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr);
			RenderChainVEData.NativeFieldInfoPtr_prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "prev");
			RenderChainVEData.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "next");
			RenderChainVEData.NativeFieldInfoPtr_groupTransformAncestor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "groupTransformAncestor");
			RenderChainVEData.NativeFieldInfoPtr_boneTransformAncestor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "boneTransformAncestor");
			RenderChainVEData.NativeFieldInfoPtr_prevDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "prevDirty");
			RenderChainVEData.NativeFieldInfoPtr_nextDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "nextDirty");
			RenderChainVEData.NativeFieldInfoPtr_hierarchyDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "hierarchyDepth");
			RenderChainVEData.NativeFieldInfoPtr_dirtiedValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "dirtiedValues");
			RenderChainVEData.NativeFieldInfoPtr_dirtyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "dirtyID");
			RenderChainVEData.NativeFieldInfoPtr_firstCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "firstCommand");
			RenderChainVEData.NativeFieldInfoPtr_lastCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "lastCommand");
			RenderChainVEData.NativeFieldInfoPtr_firstClosingCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "firstClosingCommand");
			RenderChainVEData.NativeFieldInfoPtr_lastClosingCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "lastClosingCommand");
			RenderChainVEData.NativeFieldInfoPtr_isInChain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "isInChain");
			RenderChainVEData.NativeFieldInfoPtr_isHierarchyHidden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "isHierarchyHidden");
			RenderChainVEData.NativeFieldInfoPtr_localFlipsWinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "localFlipsWinding");
			RenderChainVEData.NativeFieldInfoPtr_localTransformScaleZero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "localTransformScaleZero");
			RenderChainVEData.NativeFieldInfoPtr_worldFlipsWinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "worldFlipsWinding");
			RenderChainVEData.NativeFieldInfoPtr_clipMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "clipMethod");
			RenderChainVEData.NativeFieldInfoPtr_childrenStencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "childrenStencilRef");
			RenderChainVEData.NativeFieldInfoPtr_childrenMaskDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "childrenMaskDepth");
			RenderChainVEData.NativeFieldInfoPtr_disableNudging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "disableNudging");
			RenderChainVEData.NativeFieldInfoPtr_usesLegacyText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "usesLegacyText");
			RenderChainVEData.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "data");
			RenderChainVEData.NativeFieldInfoPtr_closingData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "closingData");
			RenderChainVEData.NativeFieldInfoPtr_verticesSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "verticesSpace");
			RenderChainVEData.NativeFieldInfoPtr_displacementUVStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "displacementUVStart");
			RenderChainVEData.NativeFieldInfoPtr_displacementUVEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "displacementUVEnd");
			RenderChainVEData.NativeFieldInfoPtr_transformID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "transformID");
			RenderChainVEData.NativeFieldInfoPtr_clipRectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "clipRectID");
			RenderChainVEData.NativeFieldInfoPtr_opacityID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "opacityID");
			RenderChainVEData.NativeFieldInfoPtr_textCoreSettingsID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "textCoreSettingsID");
			RenderChainVEData.NativeFieldInfoPtr_backgroundColorID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "backgroundColorID");
			RenderChainVEData.NativeFieldInfoPtr_borderLeftColorID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "borderLeftColorID");
			RenderChainVEData.NativeFieldInfoPtr_borderTopColorID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "borderTopColorID");
			RenderChainVEData.NativeFieldInfoPtr_borderRightColorID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "borderRightColorID");
			RenderChainVEData.NativeFieldInfoPtr_borderBottomColorID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "borderBottomColorID");
			RenderChainVEData.NativeFieldInfoPtr_tintColorID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "tintColorID");
			RenderChainVEData.NativeFieldInfoPtr_compositeOpacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "compositeOpacity");
			RenderChainVEData.NativeFieldInfoPtr_backgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "backgroundColor");
			RenderChainVEData.NativeFieldInfoPtr_prevText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "prevText");
			RenderChainVEData.NativeFieldInfoPtr_nextText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "nextText");
			RenderChainVEData.NativeFieldInfoPtr_textEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "textEntries");
			RenderChainVEData.NativeFieldInfoPtr_textures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, "textures");
			RenderChainVEData.NativeMethodInfoPtr_get_lastClosingOrLastCommand_Internal_get_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, 100668069);
			RenderChainVEData.NativeMethodInfoPtr_AllocatesID_Internal_Static_Boolean_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, 100668070);
			RenderChainVEData.NativeMethodInfoPtr_InheritsID_Internal_Static_Boolean_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr, 100668071);
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x0000679C File Offset: 0x0000499C
		public RenderChainVEData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x000C2F70 File Offset: 0x000C1170
		public RenderChainVEData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderChainVEData>.NativeClassPtr))
		{
		}

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06002963 RID: 10595 RVA: 0x000C2F84 File Offset: 0x000C1184
		// (set) Token: 0x06002964 RID: 10596 RVA: 0x000C2FB8 File Offset: 0x000C11B8
		public unsafe VisualElement prev
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_prev);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_prev), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06002965 RID: 10597 RVA: 0x000C2FE0 File Offset: 0x000C11E0
		// (set) Token: 0x06002966 RID: 10598 RVA: 0x000C3014 File Offset: 0x000C1214
		public unsafe VisualElement next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06002967 RID: 10599 RVA: 0x000C303C File Offset: 0x000C123C
		// (set) Token: 0x06002968 RID: 10600 RVA: 0x000C3070 File Offset: 0x000C1270
		public unsafe VisualElement groupTransformAncestor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_groupTransformAncestor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_groupTransformAncestor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06002969 RID: 10601 RVA: 0x000C3098 File Offset: 0x000C1298
		// (set) Token: 0x0600296A RID: 10602 RVA: 0x000C30CC File Offset: 0x000C12CC
		public unsafe VisualElement boneTransformAncestor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_boneTransformAncestor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_boneTransformAncestor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x0600296B RID: 10603 RVA: 0x000C30F4 File Offset: 0x000C12F4
		// (set) Token: 0x0600296C RID: 10604 RVA: 0x000C3128 File Offset: 0x000C1328
		public unsafe VisualElement prevDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_prevDirty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_prevDirty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x0600296D RID: 10605 RVA: 0x000C3150 File Offset: 0x000C1350
		// (set) Token: 0x0600296E RID: 10606 RVA: 0x000C3184 File Offset: 0x000C1384
		public unsafe VisualElement nextDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_nextDirty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_nextDirty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x0600296F RID: 10607 RVA: 0x000C31AC File Offset: 0x000C13AC
		// (set) Token: 0x06002970 RID: 10608 RVA: 0x000C31D4 File Offset: 0x000C13D4
		public unsafe int hierarchyDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_hierarchyDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_hierarchyDepth)) = value;
			}
		}

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06002971 RID: 10609 RVA: 0x000C31F8 File Offset: 0x000C13F8
		// (set) Token: 0x06002972 RID: 10610 RVA: 0x000C3220 File Offset: 0x000C1420
		public unsafe RenderDataDirtyTypes dirtiedValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_dirtiedValues);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_dirtiedValues)) = value;
			}
		}

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06002973 RID: 10611 RVA: 0x000C3244 File Offset: 0x000C1444
		// (set) Token: 0x06002974 RID: 10612 RVA: 0x000C326C File Offset: 0x000C146C
		public unsafe uint dirtyID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_dirtyID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_dirtyID)) = value;
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06002975 RID: 10613 RVA: 0x000C3290 File Offset: 0x000C1490
		// (set) Token: 0x06002976 RID: 10614 RVA: 0x000C32C4 File Offset: 0x000C14C4
		public unsafe RenderChainCommand firstCommand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_firstCommand);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_firstCommand), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06002977 RID: 10615 RVA: 0x000C32EC File Offset: 0x000C14EC
		// (set) Token: 0x06002978 RID: 10616 RVA: 0x000C3320 File Offset: 0x000C1520
		public unsafe RenderChainCommand lastCommand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_lastCommand);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_lastCommand), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x000C3348 File Offset: 0x000C1548
		// (set) Token: 0x0600297A RID: 10618 RVA: 0x000C337C File Offset: 0x000C157C
		public unsafe RenderChainCommand firstClosingCommand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_firstClosingCommand);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_firstClosingCommand), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x000C33A4 File Offset: 0x000C15A4
		// (set) Token: 0x0600297C RID: 10620 RVA: 0x000C33D8 File Offset: 0x000C15D8
		public unsafe RenderChainCommand lastClosingCommand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_lastClosingCommand);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_lastClosingCommand), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x000C3400 File Offset: 0x000C1600
		// (set) Token: 0x0600297E RID: 10622 RVA: 0x000C3428 File Offset: 0x000C1628
		public unsafe bool isInChain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_isInChain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_isInChain)) = value;
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x0600297F RID: 10623 RVA: 0x000C344C File Offset: 0x000C164C
		// (set) Token: 0x06002980 RID: 10624 RVA: 0x000C3474 File Offset: 0x000C1674
		public unsafe bool isHierarchyHidden
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_isHierarchyHidden);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_isHierarchyHidden)) = value;
			}
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06002981 RID: 10625 RVA: 0x000C3498 File Offset: 0x000C1698
		// (set) Token: 0x06002982 RID: 10626 RVA: 0x000C34C0 File Offset: 0x000C16C0
		public unsafe bool localFlipsWinding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_localFlipsWinding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_localFlipsWinding)) = value;
			}
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06002983 RID: 10627 RVA: 0x000C34E4 File Offset: 0x000C16E4
		// (set) Token: 0x06002984 RID: 10628 RVA: 0x000C350C File Offset: 0x000C170C
		public unsafe bool localTransformScaleZero
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_localTransformScaleZero);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_localTransformScaleZero)) = value;
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06002985 RID: 10629 RVA: 0x000C3530 File Offset: 0x000C1730
		// (set) Token: 0x06002986 RID: 10630 RVA: 0x000C3558 File Offset: 0x000C1758
		public unsafe bool worldFlipsWinding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_worldFlipsWinding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_worldFlipsWinding)) = value;
			}
		}

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06002987 RID: 10631 RVA: 0x000C357C File Offset: 0x000C177C
		// (set) Token: 0x06002988 RID: 10632 RVA: 0x000C35A4 File Offset: 0x000C17A4
		public unsafe UnityEngine.UIElements.UIR.Implementation.ClipMethod clipMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_clipMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_clipMethod)) = value;
			}
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06002989 RID: 10633 RVA: 0x000C35C8 File Offset: 0x000C17C8
		// (set) Token: 0x0600298A RID: 10634 RVA: 0x000C35F0 File Offset: 0x000C17F0
		public unsafe int childrenStencilRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_childrenStencilRef);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_childrenStencilRef)) = value;
			}
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x0600298B RID: 10635 RVA: 0x000C3614 File Offset: 0x000C1814
		// (set) Token: 0x0600298C RID: 10636 RVA: 0x000C363C File Offset: 0x000C183C
		public unsafe int childrenMaskDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_childrenMaskDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_childrenMaskDepth)) = value;
			}
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x0600298D RID: 10637 RVA: 0x000C3660 File Offset: 0x000C1860
		// (set) Token: 0x0600298E RID: 10638 RVA: 0x000C3688 File Offset: 0x000C1888
		public unsafe bool disableNudging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_disableNudging);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_disableNudging)) = value;
			}
		}

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x0600298F RID: 10639 RVA: 0x000C36AC File Offset: 0x000C18AC
		// (set) Token: 0x06002990 RID: 10640 RVA: 0x000C36D4 File Offset: 0x000C18D4
		public unsafe bool usesLegacyText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_usesLegacyText);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_usesLegacyText)) = value;
			}
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06002991 RID: 10641 RVA: 0x000C36F8 File Offset: 0x000C18F8
		// (set) Token: 0x06002992 RID: 10642 RVA: 0x000C372C File Offset: 0x000C192C
		public unsafe MeshHandle data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06002993 RID: 10643 RVA: 0x000C3754 File Offset: 0x000C1954
		// (set) Token: 0x06002994 RID: 10644 RVA: 0x000C3788 File Offset: 0x000C1988
		public unsafe MeshHandle closingData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_closingData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_closingData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06002995 RID: 10645 RVA: 0x000C37B0 File Offset: 0x000C19B0
		// (set) Token: 0x06002996 RID: 10646 RVA: 0x000C37D8 File Offset: 0x000C19D8
		public unsafe Matrix4x4 verticesSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_verticesSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_verticesSpace)) = value;
			}
		}

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06002997 RID: 10647 RVA: 0x000C37FC File Offset: 0x000C19FC
		// (set) Token: 0x06002998 RID: 10648 RVA: 0x000C3824 File Offset: 0x000C1A24
		public unsafe int displacementUVStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_displacementUVStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_displacementUVStart)) = value;
			}
		}

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06002999 RID: 10649 RVA: 0x000C3848 File Offset: 0x000C1A48
		// (set) Token: 0x0600299A RID: 10650 RVA: 0x000C3870 File Offset: 0x000C1A70
		public unsafe int displacementUVEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_displacementUVEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_displacementUVEnd)) = value;
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x0600299B RID: 10651 RVA: 0x000C3894 File Offset: 0x000C1A94
		// (set) Token: 0x0600299C RID: 10652 RVA: 0x000C38BC File Offset: 0x000C1ABC
		public unsafe BMPAlloc transformID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_transformID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_transformID)) = value;
			}
		}

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x0600299D RID: 10653 RVA: 0x000C38E0 File Offset: 0x000C1AE0
		// (set) Token: 0x0600299E RID: 10654 RVA: 0x000C3908 File Offset: 0x000C1B08
		public unsafe BMPAlloc clipRectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_clipRectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_clipRectID)) = value;
			}
		}

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x0600299F RID: 10655 RVA: 0x000C392C File Offset: 0x000C1B2C
		// (set) Token: 0x060029A0 RID: 10656 RVA: 0x000C3954 File Offset: 0x000C1B54
		public unsafe BMPAlloc opacityID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_opacityID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_opacityID)) = value;
			}
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x060029A1 RID: 10657 RVA: 0x000C3978 File Offset: 0x000C1B78
		// (set) Token: 0x060029A2 RID: 10658 RVA: 0x000C39A0 File Offset: 0x000C1BA0
		public unsafe BMPAlloc textCoreSettingsID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_textCoreSettingsID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_textCoreSettingsID)) = value;
			}
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x060029A3 RID: 10659 RVA: 0x000C39C4 File Offset: 0x000C1BC4
		// (set) Token: 0x060029A4 RID: 10660 RVA: 0x000C39EC File Offset: 0x000C1BEC
		public unsafe BMPAlloc backgroundColorID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_backgroundColorID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_backgroundColorID)) = value;
			}
		}

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x060029A5 RID: 10661 RVA: 0x000C3A10 File Offset: 0x000C1C10
		// (set) Token: 0x060029A6 RID: 10662 RVA: 0x000C3A38 File Offset: 0x000C1C38
		public unsafe BMPAlloc borderLeftColorID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_borderLeftColorID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_borderLeftColorID)) = value;
			}
		}

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x060029A7 RID: 10663 RVA: 0x000C3A5C File Offset: 0x000C1C5C
		// (set) Token: 0x060029A8 RID: 10664 RVA: 0x000C3A84 File Offset: 0x000C1C84
		public unsafe BMPAlloc borderTopColorID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_borderTopColorID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_borderTopColorID)) = value;
			}
		}

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x060029A9 RID: 10665 RVA: 0x000C3AA8 File Offset: 0x000C1CA8
		// (set) Token: 0x060029AA RID: 10666 RVA: 0x000C3AD0 File Offset: 0x000C1CD0
		public unsafe BMPAlloc borderRightColorID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_borderRightColorID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_borderRightColorID)) = value;
			}
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x060029AB RID: 10667 RVA: 0x000C3AF4 File Offset: 0x000C1CF4
		// (set) Token: 0x060029AC RID: 10668 RVA: 0x000C3B1C File Offset: 0x000C1D1C
		public unsafe BMPAlloc borderBottomColorID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_borderBottomColorID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_borderBottomColorID)) = value;
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x060029AD RID: 10669 RVA: 0x000C3B40 File Offset: 0x000C1D40
		// (set) Token: 0x060029AE RID: 10670 RVA: 0x000C3B68 File Offset: 0x000C1D68
		public unsafe BMPAlloc tintColorID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_tintColorID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_tintColorID)) = value;
			}
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x060029AF RID: 10671 RVA: 0x000C3B8C File Offset: 0x000C1D8C
		// (set) Token: 0x060029B0 RID: 10672 RVA: 0x000C3BB4 File Offset: 0x000C1DB4
		public unsafe float compositeOpacity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_compositeOpacity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_compositeOpacity)) = value;
			}
		}

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x060029B1 RID: 10673 RVA: 0x000C3BD8 File Offset: 0x000C1DD8
		// (set) Token: 0x060029B2 RID: 10674 RVA: 0x000C3C00 File Offset: 0x000C1E00
		public unsafe Color backgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_backgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_backgroundColor)) = value;
			}
		}

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x060029B3 RID: 10675 RVA: 0x000C3C24 File Offset: 0x000C1E24
		// (set) Token: 0x060029B4 RID: 10676 RVA: 0x000C3C58 File Offset: 0x000C1E58
		public unsafe VisualElement prevText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_prevText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_prevText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x060029B5 RID: 10677 RVA: 0x000C3C80 File Offset: 0x000C1E80
		// (set) Token: 0x060029B6 RID: 10678 RVA: 0x000C3CB4 File Offset: 0x000C1EB4
		public unsafe VisualElement nextText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_nextText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_nextText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x060029B7 RID: 10679 RVA: 0x000C3CDC File Offset: 0x000C1EDC
		// (set) Token: 0x060029B8 RID: 10680 RVA: 0x000C3D10 File Offset: 0x000C1F10
		public unsafe List<RenderChainTextEntry> textEntries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_textEntries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RenderChainTextEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_textEntries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x060029B9 RID: 10681 RVA: 0x000C3D38 File Offset: 0x000C1F38
		// (set) Token: 0x060029BA RID: 10682 RVA: 0x000C3D6C File Offset: 0x000C1F6C
		public unsafe BasicNode<TextureEntry> textures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_textures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BasicNode<TextureEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChainVEData.NativeFieldInfoPtr_textures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001CFF RID: 7423
		private static readonly IntPtr NativeFieldInfoPtr_prev;

		// Token: 0x04001D00 RID: 7424
		private static readonly IntPtr NativeFieldInfoPtr_next;

		// Token: 0x04001D01 RID: 7425
		private static readonly IntPtr NativeFieldInfoPtr_groupTransformAncestor;

		// Token: 0x04001D02 RID: 7426
		private static readonly IntPtr NativeFieldInfoPtr_boneTransformAncestor;

		// Token: 0x04001D03 RID: 7427
		private static readonly IntPtr NativeFieldInfoPtr_prevDirty;

		// Token: 0x04001D04 RID: 7428
		private static readonly IntPtr NativeFieldInfoPtr_nextDirty;

		// Token: 0x04001D05 RID: 7429
		private static readonly IntPtr NativeFieldInfoPtr_hierarchyDepth;

		// Token: 0x04001D06 RID: 7430
		private static readonly IntPtr NativeFieldInfoPtr_dirtiedValues;

		// Token: 0x04001D07 RID: 7431
		private static readonly IntPtr NativeFieldInfoPtr_dirtyID;

		// Token: 0x04001D08 RID: 7432
		private static readonly IntPtr NativeFieldInfoPtr_firstCommand;

		// Token: 0x04001D09 RID: 7433
		private static readonly IntPtr NativeFieldInfoPtr_lastCommand;

		// Token: 0x04001D0A RID: 7434
		private static readonly IntPtr NativeFieldInfoPtr_firstClosingCommand;

		// Token: 0x04001D0B RID: 7435
		private static readonly IntPtr NativeFieldInfoPtr_lastClosingCommand;

		// Token: 0x04001D0C RID: 7436
		private static readonly IntPtr NativeFieldInfoPtr_isInChain;

		// Token: 0x04001D0D RID: 7437
		private static readonly IntPtr NativeFieldInfoPtr_isHierarchyHidden;

		// Token: 0x04001D0E RID: 7438
		private static readonly IntPtr NativeFieldInfoPtr_localFlipsWinding;

		// Token: 0x04001D0F RID: 7439
		private static readonly IntPtr NativeFieldInfoPtr_localTransformScaleZero;

		// Token: 0x04001D10 RID: 7440
		private static readonly IntPtr NativeFieldInfoPtr_worldFlipsWinding;

		// Token: 0x04001D11 RID: 7441
		private static readonly IntPtr NativeFieldInfoPtr_clipMethod;

		// Token: 0x04001D12 RID: 7442
		private static readonly IntPtr NativeFieldInfoPtr_childrenStencilRef;

		// Token: 0x04001D13 RID: 7443
		private static readonly IntPtr NativeFieldInfoPtr_childrenMaskDepth;

		// Token: 0x04001D14 RID: 7444
		private static readonly IntPtr NativeFieldInfoPtr_disableNudging;

		// Token: 0x04001D15 RID: 7445
		private static readonly IntPtr NativeFieldInfoPtr_usesLegacyText;

		// Token: 0x04001D16 RID: 7446
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04001D17 RID: 7447
		private static readonly IntPtr NativeFieldInfoPtr_closingData;

		// Token: 0x04001D18 RID: 7448
		private static readonly IntPtr NativeFieldInfoPtr_verticesSpace;

		// Token: 0x04001D19 RID: 7449
		private static readonly IntPtr NativeFieldInfoPtr_displacementUVStart;

		// Token: 0x04001D1A RID: 7450
		private static readonly IntPtr NativeFieldInfoPtr_displacementUVEnd;

		// Token: 0x04001D1B RID: 7451
		private static readonly IntPtr NativeFieldInfoPtr_transformID;

		// Token: 0x04001D1C RID: 7452
		private static readonly IntPtr NativeFieldInfoPtr_clipRectID;

		// Token: 0x04001D1D RID: 7453
		private static readonly IntPtr NativeFieldInfoPtr_opacityID;

		// Token: 0x04001D1E RID: 7454
		private static readonly IntPtr NativeFieldInfoPtr_textCoreSettingsID;

		// Token: 0x04001D1F RID: 7455
		private static readonly IntPtr NativeFieldInfoPtr_backgroundColorID;

		// Token: 0x04001D20 RID: 7456
		private static readonly IntPtr NativeFieldInfoPtr_borderLeftColorID;

		// Token: 0x04001D21 RID: 7457
		private static readonly IntPtr NativeFieldInfoPtr_borderTopColorID;

		// Token: 0x04001D22 RID: 7458
		private static readonly IntPtr NativeFieldInfoPtr_borderRightColorID;

		// Token: 0x04001D23 RID: 7459
		private static readonly IntPtr NativeFieldInfoPtr_borderBottomColorID;

		// Token: 0x04001D24 RID: 7460
		private static readonly IntPtr NativeFieldInfoPtr_tintColorID;

		// Token: 0x04001D25 RID: 7461
		private static readonly IntPtr NativeFieldInfoPtr_compositeOpacity;

		// Token: 0x04001D26 RID: 7462
		private static readonly IntPtr NativeFieldInfoPtr_backgroundColor;

		// Token: 0x04001D27 RID: 7463
		private static readonly IntPtr NativeFieldInfoPtr_prevText;

		// Token: 0x04001D28 RID: 7464
		private static readonly IntPtr NativeFieldInfoPtr_nextText;

		// Token: 0x04001D29 RID: 7465
		private static readonly IntPtr NativeFieldInfoPtr_textEntries;

		// Token: 0x04001D2A RID: 7466
		private static readonly IntPtr NativeFieldInfoPtr_textures;

		// Token: 0x04001D2B RID: 7467
		private static readonly IntPtr NativeMethodInfoPtr_get_lastClosingOrLastCommand_Internal_get_RenderChainCommand_0;

		// Token: 0x04001D2C RID: 7468
		private static readonly IntPtr NativeMethodInfoPtr_AllocatesID_Internal_Static_Boolean_BMPAlloc_0;

		// Token: 0x04001D2D RID: 7469
		private static readonly IntPtr NativeMethodInfoPtr_InheritsID_Internal_Static_Boolean_BMPAlloc_0;
	}
}
