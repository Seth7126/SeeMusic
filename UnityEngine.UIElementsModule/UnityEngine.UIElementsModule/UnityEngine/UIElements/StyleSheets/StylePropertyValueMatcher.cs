using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.StyleSheets.Syntax;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200036D RID: 877
	public class StylePropertyValueMatcher : BaseStyleMatcher
	{
		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06002F69 RID: 12137 RVA: 0x000DE428 File Offset: 0x000DC628
		public unsafe StylePropertyValue current
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 676004, RefRangeEnd = 676006, XrefRangeStart = 676000, XrefRangeEnd = 676004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyValueMatcher.NativeMethodInfoPtr_get_current_Private_get_StylePropertyValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StylePropertyValue(intPtr);
			}
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06002F6A RID: 12138 RVA: 0x000DE474 File Offset: 0x000DC674
		public unsafe override int valueCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676006, XrefRangeEnd = 676007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_get_valueCount_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x000DE4D0 File Offset: 0x000DC6D0
		public unsafe override bool isCurrentVariable
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_get_isCurrentVariable_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06002F6C RID: 12140 RVA: 0x000DE52C File Offset: 0x000DC72C
		public unsafe override bool isCurrentComma
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676007, XrefRangeEnd = 676008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_get_isCurrentComma_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F6D RID: 12141 RVA: 0x000DE588 File Offset: 0x000DC788
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676033, RefRangeEnd = 676034, XrefRangeStart = 676008, XrefRangeEnd = 676033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MatchResult Match(UnityEngine.UIElements.StyleSheets.Syntax.Expression exp, List<StylePropertyValue> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyValueMatcher.NativeMethodInfoPtr_Match_Public_MatchResult_Expression_List_1_StylePropertyValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new MatchResult(intPtr);
		}

		// Token: 0x06002F6E RID: 12142 RVA: 0x000DE604 File Offset: 0x000DC804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676034, XrefRangeEnd = 676040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchKeyword(string keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchKeyword_Protected_Virtual_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F6F RID: 12143 RVA: 0x000DE678 File Offset: 0x000DC878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676040, XrefRangeEnd = 676045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchNumber()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchNumber_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F70 RID: 12144 RVA: 0x000DE6D4 File Offset: 0x000DC8D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchInteger()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchInteger_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x000DE730 File Offset: 0x000DC930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676045, XrefRangeEnd = 676051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchLength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchLength_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F72 RID: 12146 RVA: 0x000DE78C File Offset: 0x000DC98C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676051, XrefRangeEnd = 676057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchPercentage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchPercentage_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x000DE7E8 File Offset: 0x000DC9E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676057, XrefRangeEnd = 676069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchColor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchColor_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x000DE844 File Offset: 0x000DCA44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676069, XrefRangeEnd = 676074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchResource()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchResource_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x000DE8A0 File Offset: 0x000DCAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676074, XrefRangeEnd = 676079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchUrl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchUrl_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x000DE8FC File Offset: 0x000DCAFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676079, XrefRangeEnd = 676084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchTime_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F77 RID: 12151 RVA: 0x000DE958 File Offset: 0x000DCB58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676084, XrefRangeEnd = 676090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchCustomIdent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchCustomIdent_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x000DE9B4 File Offset: 0x000DCBB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676090, XrefRangeEnd = 676096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MatchAngle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StylePropertyValueMatcher.NativeMethodInfoPtr_MatchAngle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x000DEA10 File Offset: 0x000DCC10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676108, RefRangeEnd = 676109, XrefRangeStart = 676096, XrefRangeEnd = 676108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StylePropertyValueMatcher()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyValueMatcher.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x000DEA5C File Offset: 0x000DCC5C
		// Note: this type is marked as 'beforefieldinit'.
		static StylePropertyValueMatcher()
		{
			Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StylePropertyValueMatcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr);
			StylePropertyValueMatcher.NativeFieldInfoPtr_m_Values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, "m_Values");
			StylePropertyValueMatcher.NativeMethodInfoPtr_get_current_Private_get_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668643);
			StylePropertyValueMatcher.NativeMethodInfoPtr_get_valueCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668644);
			StylePropertyValueMatcher.NativeMethodInfoPtr_get_isCurrentVariable_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668645);
			StylePropertyValueMatcher.NativeMethodInfoPtr_get_isCurrentComma_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668646);
			StylePropertyValueMatcher.NativeMethodInfoPtr_Match_Public_MatchResult_Expression_List_1_StylePropertyValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668647);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchKeyword_Protected_Virtual_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668648);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchNumber_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668649);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchInteger_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668650);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchLength_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668651);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchPercentage_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668652);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchColor_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668653);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchResource_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668654);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchUrl_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668655);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchTime_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668656);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchCustomIdent_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668657);
			StylePropertyValueMatcher.NativeMethodInfoPtr_MatchAngle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668658);
			StylePropertyValueMatcher.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyValueMatcher>.NativeClassPtr, 100668659);
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x000DEBF4 File Offset: 0x000DCDF4
		public StylePropertyValueMatcher(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06002F7C RID: 12156 RVA: 0x000DEC00 File Offset: 0x000DCE00
		// (set) Token: 0x06002F7D RID: 12157 RVA: 0x000DEC34 File Offset: 0x000DCE34
		public unsafe List<StylePropertyValue> m_Values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyValueMatcher.NativeFieldInfoPtr_m_Values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StylePropertyValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyValueMatcher.NativeFieldInfoPtr_m_Values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040021A6 RID: 8614
		private static readonly IntPtr NativeFieldInfoPtr_m_Values;

		// Token: 0x040021A7 RID: 8615
		private static readonly IntPtr NativeMethodInfoPtr_get_current_Private_get_StylePropertyValue_0;

		// Token: 0x040021A8 RID: 8616
		private static readonly IntPtr NativeMethodInfoPtr_get_valueCount_Public_Virtual_get_Int32_0;

		// Token: 0x040021A9 RID: 8617
		private static readonly IntPtr NativeMethodInfoPtr_get_isCurrentVariable_Public_Virtual_get_Boolean_0;

		// Token: 0x040021AA RID: 8618
		private static readonly IntPtr NativeMethodInfoPtr_get_isCurrentComma_Public_Virtual_get_Boolean_0;

		// Token: 0x040021AB RID: 8619
		private static readonly IntPtr NativeMethodInfoPtr_Match_Public_MatchResult_Expression_List_1_StylePropertyValue_0;

		// Token: 0x040021AC RID: 8620
		private static readonly IntPtr NativeMethodInfoPtr_MatchKeyword_Protected_Virtual_Boolean_String_0;

		// Token: 0x040021AD RID: 8621
		private static readonly IntPtr NativeMethodInfoPtr_MatchNumber_Protected_Virtual_Boolean_0;

		// Token: 0x040021AE RID: 8622
		private static readonly IntPtr NativeMethodInfoPtr_MatchInteger_Protected_Virtual_Boolean_0;

		// Token: 0x040021AF RID: 8623
		private static readonly IntPtr NativeMethodInfoPtr_MatchLength_Protected_Virtual_Boolean_0;

		// Token: 0x040021B0 RID: 8624
		private static readonly IntPtr NativeMethodInfoPtr_MatchPercentage_Protected_Virtual_Boolean_0;

		// Token: 0x040021B1 RID: 8625
		private static readonly IntPtr NativeMethodInfoPtr_MatchColor_Protected_Virtual_Boolean_0;

		// Token: 0x040021B2 RID: 8626
		private static readonly IntPtr NativeMethodInfoPtr_MatchResource_Protected_Virtual_Boolean_0;

		// Token: 0x040021B3 RID: 8627
		private static readonly IntPtr NativeMethodInfoPtr_MatchUrl_Protected_Virtual_Boolean_0;

		// Token: 0x040021B4 RID: 8628
		private static readonly IntPtr NativeMethodInfoPtr_MatchTime_Protected_Virtual_Boolean_0;

		// Token: 0x040021B5 RID: 8629
		private static readonly IntPtr NativeMethodInfoPtr_MatchCustomIdent_Protected_Virtual_Boolean_0;

		// Token: 0x040021B6 RID: 8630
		private static readonly IntPtr NativeMethodInfoPtr_MatchAngle_Protected_Virtual_Boolean_0;

		// Token: 0x040021B7 RID: 8631
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
