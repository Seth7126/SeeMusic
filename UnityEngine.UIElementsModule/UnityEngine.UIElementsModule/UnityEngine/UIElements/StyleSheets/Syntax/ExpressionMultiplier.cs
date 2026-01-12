using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets.Syntax
{
	// Token: 0x02000373 RID: 883
	[StructLayout(2)]
	public struct ExpressionMultiplier
	{
		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06002F8D RID: 12173 RVA: 0x000DEF54 File Offset: 0x000DD154
		// (set) Token: 0x06002F8E RID: 12174 RVA: 0x000DEF98 File Offset: 0x000DD198
		public unsafe ExpressionMultiplierType type
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionMultiplier.NativeMethodInfoPtr_get_type_Public_get_ExpressionMultiplierType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676114, XrefRangeEnd = 676115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionMultiplier.NativeMethodInfoPtr_set_type_Public_set_Void_ExpressionMultiplierType_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x000DEFE0 File Offset: 0x000DD1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676115, XrefRangeEnd = 676116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionMultiplier(ExpressionMultiplierType type = ExpressionMultiplierType.None)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionMultiplier.NativeMethodInfoPtr__ctor_Public_Void_ExpressionMultiplierType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x000DF028 File Offset: 0x000DD228
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 676116, RefRangeEnd = 676118, XrefRangeStart = 676116, XrefRangeEnd = 676116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetType(ExpressionMultiplierType value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionMultiplier.NativeMethodInfoPtr_SetType_Private_Void_ExpressionMultiplierType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x000DF070 File Offset: 0x000DD270
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionMultiplier()
		{
			Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets.Syntax", "ExpressionMultiplier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr);
			ExpressionMultiplier.NativeFieldInfoPtr_Infinity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr, "Infinity");
			ExpressionMultiplier.NativeFieldInfoPtr_m_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr, "m_Type");
			ExpressionMultiplier.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr, "min");
			ExpressionMultiplier.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr, "max");
			ExpressionMultiplier.NativeMethodInfoPtr_get_type_Public_get_ExpressionMultiplierType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr, 100668661);
			ExpressionMultiplier.NativeMethodInfoPtr_set_type_Public_set_Void_ExpressionMultiplierType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr, 100668662);
			ExpressionMultiplier.NativeMethodInfoPtr__ctor_Public_Void_ExpressionMultiplierType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr, 100668663);
			ExpressionMultiplier.NativeMethodInfoPtr_SetType_Private_Void_ExpressionMultiplierType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr, 100668664);
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x000DF140 File Offset: 0x000DD340
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ExpressionMultiplier>.NativeClassPtr, ref this));
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06002F93 RID: 12179 RVA: 0x000DF154 File Offset: 0x000DD354
		// (set) Token: 0x06002F94 RID: 12180 RVA: 0x000DF172 File Offset: 0x000DD372
		public unsafe static int Infinity
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ExpressionMultiplier.NativeFieldInfoPtr_Infinity, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpressionMultiplier.NativeFieldInfoPtr_Infinity, (void*)(&value));
			}
		}

		// Token: 0x040021DF RID: 8671
		private static readonly IntPtr NativeFieldInfoPtr_Infinity;

		// Token: 0x040021E0 RID: 8672
		private static readonly IntPtr NativeFieldInfoPtr_m_Type;

		// Token: 0x040021E1 RID: 8673
		private static readonly IntPtr NativeFieldInfoPtr_min;

		// Token: 0x040021E2 RID: 8674
		private static readonly IntPtr NativeFieldInfoPtr_max;

		// Token: 0x040021E3 RID: 8675
		private static readonly IntPtr NativeMethodInfoPtr_get_type_Public_get_ExpressionMultiplierType_0;

		// Token: 0x040021E4 RID: 8676
		private static readonly IntPtr NativeMethodInfoPtr_set_type_Public_set_Void_ExpressionMultiplierType_0;

		// Token: 0x040021E5 RID: 8677
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionMultiplierType_0;

		// Token: 0x040021E6 RID: 8678
		private static readonly IntPtr NativeMethodInfoPtr_SetType_Private_Void_ExpressionMultiplierType_0;

		// Token: 0x040021E7 RID: 8679
		[FieldOffset(0)]
		public ExpressionMultiplierType m_Type;

		// Token: 0x040021E8 RID: 8680
		[FieldOffset(4)]
		public int min;

		// Token: 0x040021E9 RID: 8681
		[FieldOffset(8)]
		public int max;
	}
}
