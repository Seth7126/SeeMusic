using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200029C RID: 668
	[Serializable]
	public class StyleProperty : Object
	{
		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06002445 RID: 9285 RVA: 0x000ABC78 File Offset: 0x000A9E78
		// (set) Token: 0x06002454 RID: 9300 RVA: 0x000ABFC5 File Offset: 0x000AA1C5
		public unsafe string name
		{
			[CallerCount(169)]
			[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleProperty.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06002446 RID: 9286 RVA: 0x000ABCC4 File Offset: 0x000A9EC4
		// (set) Token: 0x06002457 RID: 9303 RVA: 0x000ABFF2 File Offset: 0x000AA1F2
		public unsafe Il2CppStructArray<StyleValueHandle> values
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 652911, RefRangeEnd = 652991, XrefRangeStart = 652911, XrefRangeEnd = 652991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleProperty.NativeMethodInfoPtr_get_values_Public_get_Il2CppStructArray_1_StyleValueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<StyleValueHandle>>(intPtr3) : null;
			}
			set
			{
				this.m_Values = value;
			}
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x000ABD1C File Offset: 0x000A9F1C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleProperty()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleProperty>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleProperty.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x000ABD68 File Offset: 0x000A9F68
		// Note: this type is marked as 'beforefieldinit'.
		static StyleProperty()
		{
			Il2CppClassPointerStore<StyleProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleProperty");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleProperty>.NativeClassPtr);
			StyleProperty.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleProperty>.NativeClassPtr, "m_Name");
			StyleProperty.NativeFieldInfoPtr_m_Line = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleProperty>.NativeClassPtr, "m_Line");
			StyleProperty.NativeFieldInfoPtr_m_Values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleProperty>.NativeClassPtr, "m_Values");
			StyleProperty.NativeFieldInfoPtr_isCustomProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleProperty>.NativeClassPtr, "isCustomProperty");
			StyleProperty.NativeFieldInfoPtr_requireVariableResolve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleProperty>.NativeClassPtr, "requireVariableResolve");
			StyleProperty.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleProperty>.NativeClassPtr, 100667586);
			StyleProperty.NativeMethodInfoPtr_get_values_Public_get_Il2CppStructArray_1_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleProperty>.NativeClassPtr, 100667587);
			StyleProperty.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleProperty>.NativeClassPtr, 100667588);
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleProperty(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x0600244A RID: 9290 RVA: 0x000ABE38 File Offset: 0x000AA038
		// (set) Token: 0x0600244B RID: 9291 RVA: 0x000ABE61 File Offset: 0x000AA061
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleProperty.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleProperty.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x0600244C RID: 9292 RVA: 0x000ABE88 File Offset: 0x000AA088
		// (set) Token: 0x0600244D RID: 9293 RVA: 0x000ABEB0 File Offset: 0x000AA0B0
		public unsafe int m_Line
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleProperty.NativeFieldInfoPtr_m_Line);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleProperty.NativeFieldInfoPtr_m_Line)) = value;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x0600244E RID: 9294 RVA: 0x000ABED4 File Offset: 0x000AA0D4
		// (set) Token: 0x0600244F RID: 9295 RVA: 0x000ABF08 File Offset: 0x000AA108
		public unsafe Il2CppStructArray<StyleValueHandle> m_Values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleProperty.NativeFieldInfoPtr_m_Values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<StyleValueHandle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleProperty.NativeFieldInfoPtr_m_Values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002450 RID: 9296 RVA: 0x000ABF30 File Offset: 0x000AA130
		// (set) Token: 0x06002451 RID: 9297 RVA: 0x000ABF58 File Offset: 0x000AA158
		public unsafe bool isCustomProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleProperty.NativeFieldInfoPtr_isCustomProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleProperty.NativeFieldInfoPtr_isCustomProperty)) = value;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002452 RID: 9298 RVA: 0x000ABF7C File Offset: 0x000AA17C
		// (set) Token: 0x06002453 RID: 9299 RVA: 0x000ABFA4 File Offset: 0x000AA1A4
		public unsafe bool requireVariableResolve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleProperty.NativeFieldInfoPtr_requireVariableResolve);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleProperty.NativeFieldInfoPtr_requireVariableResolve)) = value;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06002455 RID: 9301 RVA: 0x000ABFD0 File Offset: 0x000AA1D0
		// (set) Token: 0x06002456 RID: 9302 RVA: 0x000ABFE8 File Offset: 0x000AA1E8
		public int line
		{
			get
			{
				return this.m_Line;
			}
			set
			{
				this.m_Line = value;
			}
		}

		// Token: 0x0400197F RID: 6527
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04001980 RID: 6528
		private static readonly IntPtr NativeFieldInfoPtr_m_Line;

		// Token: 0x04001981 RID: 6529
		private static readonly IntPtr NativeFieldInfoPtr_m_Values;

		// Token: 0x04001982 RID: 6530
		private static readonly IntPtr NativeFieldInfoPtr_isCustomProperty;

		// Token: 0x04001983 RID: 6531
		private static readonly IntPtr NativeFieldInfoPtr_requireVariableResolve;

		// Token: 0x04001984 RID: 6532
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x04001985 RID: 6533
		private static readonly IntPtr NativeMethodInfoPtr_get_values_Public_get_Il2CppStructArray_1_StyleValueHandle_0;

		// Token: 0x04001986 RID: 6534
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
