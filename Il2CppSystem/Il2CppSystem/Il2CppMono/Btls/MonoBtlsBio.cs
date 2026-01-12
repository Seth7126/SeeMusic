using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMono.Btls
{
	// Token: 0x02000068 RID: 104
	public class MonoBtlsBio : MonoBtlsObject
	{
		// Token: 0x060003D5 RID: 981 RVA: 0x000144D0 File Offset: 0x000126D0
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoBtlsBio(MonoBtlsBio.BoringBioHandle handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoBtlsBio>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBio.NativeMethodInfoPtr__ctor_Internal_Void_BoringBioHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00014534 File Offset: 0x00012734
		public new unsafe MonoBtlsBio.BoringBioHandle Handle
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 562754, RefRangeEnd = 562761, XrefRangeStart = 562751, XrefRangeEnd = 562754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBio.NativeMethodInfoPtr_get_Handle_FamOrAssem_get_BoringBioHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoBtlsBio.BoringBioHandle>(intPtr3) : null;
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0001458C File Offset: 0x0001278C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562761, XrefRangeEnd = 562763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void mono_btls_bio_free(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoBtlsBio.NativeMethodInfoPtr_mono_btls_bio_free_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000145D4 File Offset: 0x000127D4
		// Note: this type is marked as 'beforefieldinit'.
		static MonoBtlsBio()
		{
			Il2CppClassPointerStore<MonoBtlsBio>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Btls", "MonoBtlsBio");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsBio>.NativeClassPtr);
			MonoBtlsBio.NativeMethodInfoPtr__ctor_Internal_Void_BoringBioHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBio>.NativeClassPtr, 100663679);
			MonoBtlsBio.NativeMethodInfoPtr_get_Handle_FamOrAssem_get_BoringBioHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBio>.NativeClassPtr, 100663680);
			MonoBtlsBio.NativeMethodInfoPtr_mono_btls_bio_free_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBio>.NativeClassPtr, 100663681);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00014640 File Offset: 0x00012840
		public MonoBtlsBio(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BoringBioHandle_0;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_FamOrAssem_get_BoringBioHandle_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_mono_btls_bio_free_Private_Static_Void_IntPtr_0;

		// Token: 0x02000069 RID: 105
		public class BoringBioHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x060003DA RID: 986 RVA: 0x0001464C File Offset: 0x0001284C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562745, XrefRangeEnd = 562751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoBtlsBio.BoringBioHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003DB RID: 987 RVA: 0x000146A7 File Offset: 0x000128A7
			// Note: this type is marked as 'beforefieldinit'.
			static BoringBioHandle()
			{
				Il2CppClassPointerStore<MonoBtlsBio.BoringBioHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoBtlsBio>.NativeClassPtr, "BoringBioHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoBtlsBio.BoringBioHandle>.NativeClassPtr);
				MonoBtlsBio.BoringBioHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoBtlsBio.BoringBioHandle>.NativeClassPtr, 100663683);
			}

			// Token: 0x060003DC RID: 988 RVA: 0x000146DB File Offset: 0x000128DB
			public BoringBioHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000290 RID: 656
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}
	}
}
