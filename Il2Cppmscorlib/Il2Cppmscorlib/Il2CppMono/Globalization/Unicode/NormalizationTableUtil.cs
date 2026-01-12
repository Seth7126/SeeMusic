using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Globalization.Unicode
{
	// Token: 0x02000059 RID: 89
	public class NormalizationTableUtil : Object
	{
		// Token: 0x06000224 RID: 548 RVA: 0x0000D4CC File Offset: 0x0000B6CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188039, RefRangeEnd = 1188040, XrefRangeStart = 1187949, XrefRangeEnd = 1188039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int PropIdx(int cp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NormalizationTableUtil.NativeMethodInfoPtr_PropIdx_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000D520 File Offset: 0x0000B720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188046, RefRangeEnd = 1188047, XrefRangeStart = 1188040, XrefRangeEnd = 1188046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MapIdx(int cp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NormalizationTableUtil.NativeMethodInfoPtr_MapIdx_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000D574 File Offset: 0x0000B774
		// Note: this type is marked as 'beforefieldinit'.
		static NormalizationTableUtil()
		{
			Il2CppClassPointerStore<NormalizationTableUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Globalization.Unicode", "NormalizationTableUtil");
			NormalizationTableUtil.NativeFieldInfoPtr_Prop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NormalizationTableUtil>.NativeClassPtr, "Prop");
			NormalizationTableUtil.NativeFieldInfoPtr_Map = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NormalizationTableUtil>.NativeClassPtr, "Map");
			NormalizationTableUtil.NativeFieldInfoPtr_Combining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NormalizationTableUtil>.NativeClassPtr, "Combining");
			NormalizationTableUtil.NativeFieldInfoPtr_Composite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NormalizationTableUtil>.NativeClassPtr, "Composite");
			NormalizationTableUtil.NativeFieldInfoPtr_Helper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NormalizationTableUtil>.NativeClassPtr, "Helper");
			NormalizationTableUtil.NativeMethodInfoPtr_PropIdx_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NormalizationTableUtil>.NativeClassPtr, 100663531);
			NormalizationTableUtil.NativeMethodInfoPtr_MapIdx_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NormalizationTableUtil>.NativeClassPtr, 100663532);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000215C File Offset: 0x0000035C
		public NormalizationTableUtil(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000D628 File Offset: 0x0000B828
		// (set) Token: 0x06000229 RID: 553 RVA: 0x0000D653 File Offset: 0x0000B853
		public unsafe static CodePointIndexer Prop
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NormalizationTableUtil.NativeFieldInfoPtr_Prop, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NormalizationTableUtil.NativeFieldInfoPtr_Prop, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000D668 File Offset: 0x0000B868
		// (set) Token: 0x0600022B RID: 555 RVA: 0x0000D693 File Offset: 0x0000B893
		public unsafe static CodePointIndexer Map
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NormalizationTableUtil.NativeFieldInfoPtr_Map, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NormalizationTableUtil.NativeFieldInfoPtr_Map, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000D6A8 File Offset: 0x0000B8A8
		// (set) Token: 0x0600022D RID: 557 RVA: 0x0000D6D3 File Offset: 0x0000B8D3
		public unsafe static CodePointIndexer Combining
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NormalizationTableUtil.NativeFieldInfoPtr_Combining, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NormalizationTableUtil.NativeFieldInfoPtr_Combining, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000D6E8 File Offset: 0x0000B8E8
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000D713 File Offset: 0x0000B913
		public unsafe static CodePointIndexer Composite
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NormalizationTableUtil.NativeFieldInfoPtr_Composite, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NormalizationTableUtil.NativeFieldInfoPtr_Composite, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000D728 File Offset: 0x0000B928
		// (set) Token: 0x06000231 RID: 561 RVA: 0x0000D753 File Offset: 0x0000B953
		public unsafe static CodePointIndexer Helper
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NormalizationTableUtil.NativeFieldInfoPtr_Helper, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NormalizationTableUtil.NativeFieldInfoPtr_Helper, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeFieldInfoPtr_Prop;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeFieldInfoPtr_Map;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeFieldInfoPtr_Combining;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeFieldInfoPtr_Composite;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeFieldInfoPtr_Helper;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr_PropIdx_Public_Static_Int32_Int32_0;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr_MapIdx_Public_Static_Int32_Int32_0;
	}
}
