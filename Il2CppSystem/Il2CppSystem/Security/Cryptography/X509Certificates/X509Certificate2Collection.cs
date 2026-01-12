using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x02000150 RID: 336
	public class X509Certificate2Collection : X509CertificateCollection
	{
		// Token: 0x0600132B RID: 4907 RVA: 0x000631F8 File Offset: 0x000613F8
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 515669, RefRangeEnd = 515691, XrefRangeStart = 515669, XrefRangeEnd = 515691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2Collection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2Collection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x00063244 File Offset: 0x00061444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585853, XrefRangeEnd = 585862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2Collection(X509Certificate2Collection certificates)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificates);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2Collection.NativeMethodInfoPtr__ctor_Public_Void_X509Certificate2Collection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000585 RID: 1413
		public unsafe X509Certificate2 this[int index]
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 585864, RefRangeEnd = 585866, XrefRangeStart = 585862, XrefRangeEnd = 585864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2Collection.NativeMethodInfoPtr_get_Item_Public_get_X509Certificate2_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2>(intPtr3) : null;
				}
			}
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x00063310 File Offset: 0x00061510
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 585874, RefRangeEnd = 585876, XrefRangeStart = 585866, XrefRangeEnd = 585874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Add(X509Certificate2 certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2Collection.NativeMethodInfoPtr_Add_Public_Int32_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x00063378 File Offset: 0x00061578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585876, XrefRangeEnd = 585884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRange(X509Certificate2Collection certificates)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificates);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2Collection.NativeMethodInfoPtr_AddRange_Public_Void_X509Certificate2Collection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x000633D4 File Offset: 0x000615D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585896, RefRangeEnd = 585897, XrefRangeStart = 585884, XrefRangeEnd = 585896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(X509Certificate2 certificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2Collection.NativeMethodInfoPtr_Contains_Public_Boolean_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x0006343C File Offset: 0x0006163C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585897, XrefRangeEnd = 585923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetKeyIdentifier(X509Certificate2 x)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2Collection.NativeMethodInfoPtr_GetKeyIdentifier_Private_String_X509Certificate2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x000634A0 File Offset: 0x000616A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 586040, RefRangeEnd = 586044, XrefRangeStart = 585923, XrefRangeEnd = 586040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Certificate2Collection Find(X509FindType findType, Object findValue, bool validOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref findType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(findValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref validOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2Collection.NativeMethodInfoPtr_Find_Public_X509Certificate2Collection_X509FindType_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2Collection>(intPtr3) : null;
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x00063534 File Offset: 0x00061734
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 586052, RefRangeEnd = 586054, XrefRangeStart = 586044, XrefRangeEnd = 586052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe X509Certificate2Enumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Certificate2Collection.NativeMethodInfoPtr_GetEnumerator_Public_X509Certificate2Enumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate2Enumerator>(intPtr3) : null;
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0006358C File Offset: 0x0006178C
		// Note: this type is marked as 'beforefieldinit'.
		static X509Certificate2Collection()
		{
			Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X509Certificate2Collection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr);
			X509Certificate2Collection.NativeFieldInfoPtr_newline_split = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr, "newline_split");
			X509Certificate2Collection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr, 100665762);
			X509Certificate2Collection.NativeMethodInfoPtr__ctor_Public_Void_X509Certificate2Collection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr, 100665763);
			X509Certificate2Collection.NativeMethodInfoPtr_get_Item_Public_get_X509Certificate2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr, 100665764);
			X509Certificate2Collection.NativeMethodInfoPtr_Add_Public_Int32_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr, 100665765);
			X509Certificate2Collection.NativeMethodInfoPtr_AddRange_Public_Void_X509Certificate2Collection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr, 100665766);
			X509Certificate2Collection.NativeMethodInfoPtr_Contains_Public_Boolean_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr, 100665767);
			X509Certificate2Collection.NativeMethodInfoPtr_GetKeyIdentifier_Private_String_X509Certificate2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr, 100665768);
			X509Certificate2Collection.NativeMethodInfoPtr_Find_Public_X509Certificate2Collection_X509FindType_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr, 100665769);
			X509Certificate2Collection.NativeMethodInfoPtr_GetEnumerator_Public_X509Certificate2Enumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Certificate2Collection>.NativeClassPtr, 100665770);
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x00063684 File Offset: 0x00061884
		public X509Certificate2Collection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x00063690 File Offset: 0x00061890
		// (set) Token: 0x06001337 RID: 4919 RVA: 0x000636BB File Offset: 0x000618BB
		public unsafe static Il2CppStringArray newline_split
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(X509Certificate2Collection.NativeFieldInfoPtr_newline_split, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(X509Certificate2Collection.NativeFieldInfoPtr_newline_split, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000FB7 RID: 4023
		private static readonly IntPtr NativeFieldInfoPtr_newline_split;

		// Token: 0x04000FB8 RID: 4024
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000FB9 RID: 4025
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_X509Certificate2Collection_0;

		// Token: 0x04000FBA RID: 4026
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_X509Certificate2_Int32_0;

		// Token: 0x04000FBB RID: 4027
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Int32_X509Certificate2_0;

		// Token: 0x04000FBC RID: 4028
		private static readonly IntPtr NativeMethodInfoPtr_AddRange_Public_Void_X509Certificate2Collection_0;

		// Token: 0x04000FBD RID: 4029
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_X509Certificate2_0;

		// Token: 0x04000FBE RID: 4030
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyIdentifier_Private_String_X509Certificate2_0;

		// Token: 0x04000FBF RID: 4031
		private static readonly IntPtr NativeMethodInfoPtr_Find_Public_X509Certificate2Collection_X509FindType_Object_Boolean_0;

		// Token: 0x04000FC0 RID: 4032
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_X509Certificate2Enumerator_0;
	}
}
