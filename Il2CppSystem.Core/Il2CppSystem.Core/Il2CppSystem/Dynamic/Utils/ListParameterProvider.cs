using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppSystem.Dynamic.Utils
{
	// Token: 0x02000360 RID: 864
	public sealed class ListParameterProvider : ListProvider<ParameterExpression>
	{
		// Token: 0x06001C74 RID: 7284 RVA: 0x0009FA64 File Offset: 0x0009DC64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875533, XrefRangeEnd = 875538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListParameterProvider(IParameterProvider provider, ParameterExpression arg0)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListParameterProvider>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListParameterProvider.NativeMethodInfoPtr__ctor_Internal_Void_IParameterProvider_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001C75 RID: 7285 RVA: 0x0009FAE0 File Offset: 0x0009DCE0
		public unsafe override ParameterExpression First
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListParameterProvider.NativeMethodInfoPtr_get_First_Protected_Virtual_get_ParameterExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001C76 RID: 7286 RVA: 0x0009FB38 File Offset: 0x0009DD38
		public unsafe override int ElementCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875538, XrefRangeEnd = 875542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListParameterProvider.NativeMethodInfoPtr_get_ElementCount_Protected_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x0009FB88 File Offset: 0x0009DD88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875542, XrefRangeEnd = 875546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ParameterExpression GetElement(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListParameterProvider.NativeMethodInfoPtr_GetElement_Protected_Virtual_ParameterExpression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr3) : null;
			}
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x0009FBF0 File Offset: 0x0009DDF0
		// Note: this type is marked as 'beforefieldinit'.
		static ListParameterProvider()
		{
			Il2CppClassPointerStore<ListParameterProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic.Utils", "ListParameterProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListParameterProvider>.NativeClassPtr);
			ListParameterProvider.NativeFieldInfoPtr__provider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListParameterProvider>.NativeClassPtr, "_provider");
			ListParameterProvider.NativeFieldInfoPtr__arg0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListParameterProvider>.NativeClassPtr, "_arg0");
			ListParameterProvider.NativeMethodInfoPtr__ctor_Internal_Void_IParameterProvider_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListParameterProvider>.NativeClassPtr, 100666808);
			ListParameterProvider.NativeMethodInfoPtr_get_First_Protected_Virtual_get_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListParameterProvider>.NativeClassPtr, 100666809);
			ListParameterProvider.NativeMethodInfoPtr_get_ElementCount_Protected_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListParameterProvider>.NativeClassPtr, 100666810);
			ListParameterProvider.NativeMethodInfoPtr_GetElement_Protected_Virtual_ParameterExpression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListParameterProvider>.NativeClassPtr, 100666811);
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x0009FC98 File Offset: 0x0009DE98
		public ListParameterProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001C7A RID: 7290 RVA: 0x0009FCA4 File Offset: 0x0009DEA4
		// (set) Token: 0x06001C7B RID: 7291 RVA: 0x0009FCD8 File Offset: 0x0009DED8
		public unsafe IParameterProvider _provider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListParameterProvider.NativeFieldInfoPtr__provider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParameterProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListParameterProvider.NativeFieldInfoPtr__provider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001C7C RID: 7292 RVA: 0x0009FD00 File Offset: 0x0009DF00
		// (set) Token: 0x06001C7D RID: 7293 RVA: 0x0009FD34 File Offset: 0x0009DF34
		public unsafe ParameterExpression _arg0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListParameterProvider.NativeFieldInfoPtr__arg0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParameterExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListParameterProvider.NativeFieldInfoPtr__arg0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001331 RID: 4913
		private static readonly IntPtr NativeFieldInfoPtr__provider;

		// Token: 0x04001332 RID: 4914
		private static readonly IntPtr NativeFieldInfoPtr__arg0;

		// Token: 0x04001333 RID: 4915
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IParameterProvider_ParameterExpression_0;

		// Token: 0x04001334 RID: 4916
		private static readonly IntPtr NativeMethodInfoPtr_get_First_Protected_Virtual_get_ParameterExpression_0;

		// Token: 0x04001335 RID: 4917
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementCount_Protected_Virtual_get_Int32_0;

		// Token: 0x04001336 RID: 4918
		private static readonly IntPtr NativeMethodInfoPtr_GetElement_Protected_Virtual_ParameterExpression_Int32_0;
	}
}
