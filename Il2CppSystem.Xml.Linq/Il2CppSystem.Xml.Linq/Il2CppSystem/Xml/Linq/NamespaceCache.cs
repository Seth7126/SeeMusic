using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x02000018 RID: 24
	public sealed class NamespaceCache : ValueType
	{
		// Token: 0x06000138 RID: 312 RVA: 0x000086D0 File Offset: 0x000068D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1154827, XrefRangeEnd = 1154830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XNamespace Get(string namespaceName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NamespaceCache.NativeMethodInfoPtr_Get_Public_XNamespace_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr3) : null;
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00008744 File Offset: 0x00006944
		// Note: this type is marked as 'beforefieldinit'.
		static NamespaceCache()
		{
			Il2CppClassPointerStore<NamespaceCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "NamespaceCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NamespaceCache>.NativeClassPtr);
			NamespaceCache.NativeFieldInfoPtr__ns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceCache>.NativeClassPtr, "_ns");
			NamespaceCache.NativeFieldInfoPtr__namespaceName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NamespaceCache>.NativeClassPtr, "_namespaceName");
			NamespaceCache.NativeMethodInfoPtr_Get_Public_XNamespace_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NamespaceCache>.NativeClassPtr, 100663454);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000080D2 File Offset: 0x000062D2
		public NamespaceCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000087B0 File Offset: 0x000069B0
		public NamespaceCache()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NamespaceCache>.NativeClassPtr))
		{
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600013C RID: 316 RVA: 0x000087C4 File Offset: 0x000069C4
		// (set) Token: 0x0600013D RID: 317 RVA: 0x000087F8 File Offset: 0x000069F8
		public unsafe XNamespace _ns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceCache.NativeFieldInfoPtr__ns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XNamespace>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceCache.NativeFieldInfoPtr__ns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00008820 File Offset: 0x00006A20
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00008849 File Offset: 0x00006A49
		public unsafe string _namespaceName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceCache.NativeFieldInfoPtr__namespaceName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NamespaceCache.NativeFieldInfoPtr__namespaceName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeFieldInfoPtr__ns;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeFieldInfoPtr__namespaceName;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_XNamespace_String_0;
	}
}
