using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000059 RID: 89
	[Serializable]
	public class StencilStateData : Object
	{
		// Token: 0x060005F0 RID: 1520 RVA: 0x0001DA98 File Offset: 0x0001BC98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 726194, RefRangeEnd = 726197, XrefRangeStart = 726084, XrefRangeEnd = 726194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StencilStateData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StencilStateData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StencilStateData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001DAE4 File Offset: 0x0001BCE4
		// Note: this type is marked as 'beforefieldinit'.
		static StencilStateData()
		{
			Il2CppClassPointerStore<StencilStateData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "StencilStateData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StencilStateData>.NativeClassPtr);
			StencilStateData.NativeFieldInfoPtr_overrideStencilState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilStateData>.NativeClassPtr, "overrideStencilState");
			StencilStateData.NativeFieldInfoPtr_stencilReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilStateData>.NativeClassPtr, "stencilReference");
			StencilStateData.NativeFieldInfoPtr_stencilCompareFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilStateData>.NativeClassPtr, "stencilCompareFunction");
			StencilStateData.NativeFieldInfoPtr_passOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilStateData>.NativeClassPtr, "passOperation");
			StencilStateData.NativeFieldInfoPtr_failOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilStateData>.NativeClassPtr, "failOperation");
			StencilStateData.NativeFieldInfoPtr_zFailOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StencilStateData>.NativeClassPtr, "zFailOperation");
			StencilStateData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StencilStateData>.NativeClassPtr, 100663917);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public StencilStateData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0001DBA0 File Offset: 0x0001BDA0
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0001DBC8 File Offset: 0x0001BDC8
		public unsafe bool overrideStencilState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_overrideStencilState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_overrideStencilState)) = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001DBEC File Offset: 0x0001BDEC
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0001DC14 File Offset: 0x0001BE14
		public unsafe int stencilReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_stencilReference);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_stencilReference)) = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0001DC38 File Offset: 0x0001BE38
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0001DC60 File Offset: 0x0001BE60
		public unsafe CompareFunction stencilCompareFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_stencilCompareFunction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_stencilCompareFunction)) = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001DC84 File Offset: 0x0001BE84
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0001DCAC File Offset: 0x0001BEAC
		public unsafe StencilOp passOperation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_passOperation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_passOperation)) = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0001DCD0 File Offset: 0x0001BED0
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x0001DCF8 File Offset: 0x0001BEF8
		public unsafe StencilOp failOperation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_failOperation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_failOperation)) = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0001DD1C File Offset: 0x0001BF1C
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x0001DD44 File Offset: 0x0001BF44
		public unsafe StencilOp zFailOperation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_zFailOperation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StencilStateData.NativeFieldInfoPtr_zFailOperation)) = value;
			}
		}

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeFieldInfoPtr_overrideStencilState;

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeFieldInfoPtr_stencilReference;

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeFieldInfoPtr_stencilCompareFunction;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeFieldInfoPtr_passOperation;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeFieldInfoPtr_failOperation;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeFieldInfoPtr_zFailOperation;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
