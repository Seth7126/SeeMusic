using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppSystem.Dynamic.Utils
{
	// Token: 0x0200035F RID: 863
	public sealed class ListArgumentProvider : ListProvider<Expression>
	{
		// Token: 0x06001C6A RID: 7274 RVA: 0x0009F76C File Offset: 0x0009D96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875520, XrefRangeEnd = 875525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListArgumentProvider(IArgumentProvider provider, Expression arg0)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListArgumentProvider>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListArgumentProvider.NativeMethodInfoPtr__ctor_Internal_Void_IArgumentProvider_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001C6B RID: 7275 RVA: 0x0009F7E8 File Offset: 0x0009D9E8
		public unsafe override Expression First
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListArgumentProvider.NativeMethodInfoPtr_get_First_Protected_Virtual_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x0009F840 File Offset: 0x0009DA40
		public unsafe override int ElementCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875525, XrefRangeEnd = 875529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListArgumentProvider.NativeMethodInfoPtr_get_ElementCount_Protected_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x0009F890 File Offset: 0x0009DA90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 875529, XrefRangeEnd = 875533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression GetElement(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListArgumentProvider.NativeMethodInfoPtr_GetElement_Protected_Virtual_Expression_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x0009F8F8 File Offset: 0x0009DAF8
		// Note: this type is marked as 'beforefieldinit'.
		static ListArgumentProvider()
		{
			Il2CppClassPointerStore<ListArgumentProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic.Utils", "ListArgumentProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListArgumentProvider>.NativeClassPtr);
			ListArgumentProvider.NativeFieldInfoPtr__provider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListArgumentProvider>.NativeClassPtr, "_provider");
			ListArgumentProvider.NativeFieldInfoPtr__arg0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListArgumentProvider>.NativeClassPtr, "_arg0");
			ListArgumentProvider.NativeMethodInfoPtr__ctor_Internal_Void_IArgumentProvider_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListArgumentProvider>.NativeClassPtr, 100666804);
			ListArgumentProvider.NativeMethodInfoPtr_get_First_Protected_Virtual_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListArgumentProvider>.NativeClassPtr, 100666805);
			ListArgumentProvider.NativeMethodInfoPtr_get_ElementCount_Protected_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListArgumentProvider>.NativeClassPtr, 100666806);
			ListArgumentProvider.NativeMethodInfoPtr_GetElement_Protected_Virtual_Expression_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListArgumentProvider>.NativeClassPtr, 100666807);
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x0009F9A0 File Offset: 0x0009DBA0
		public ListArgumentProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x0009F9AC File Offset: 0x0009DBAC
		// (set) Token: 0x06001C71 RID: 7281 RVA: 0x0009F9E0 File Offset: 0x0009DBE0
		public unsafe IArgumentProvider _provider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListArgumentProvider.NativeFieldInfoPtr__provider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IArgumentProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListArgumentProvider.NativeFieldInfoPtr__provider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001C72 RID: 7282 RVA: 0x0009FA08 File Offset: 0x0009DC08
		// (set) Token: 0x06001C73 RID: 7283 RVA: 0x0009FA3C File Offset: 0x0009DC3C
		public unsafe Expression _arg0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListArgumentProvider.NativeFieldInfoPtr__arg0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListArgumentProvider.NativeFieldInfoPtr__arg0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400132B RID: 4907
		private static readonly IntPtr NativeFieldInfoPtr__provider;

		// Token: 0x0400132C RID: 4908
		private static readonly IntPtr NativeFieldInfoPtr__arg0;

		// Token: 0x0400132D RID: 4909
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IArgumentProvider_Expression_0;

		// Token: 0x0400132E RID: 4910
		private static readonly IntPtr NativeMethodInfoPtr_get_First_Protected_Virtual_get_Expression_0;

		// Token: 0x0400132F RID: 4911
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementCount_Protected_Virtual_get_Int32_0;

		// Token: 0x04001330 RID: 4912
		private static readonly IntPtr NativeMethodInfoPtr_GetElement_Protected_Virtual_Expression_Int32_0;
	}
}
