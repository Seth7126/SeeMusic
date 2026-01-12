using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000FB RID: 251
	public class ReflectionAttributeProvider : Object
	{
		// Token: 0x06000C36 RID: 3126 RVA: 0x00044174 File Offset: 0x00042374
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 894352, RefRangeEnd = 894355, XrefRangeStart = 894347, XrefRangeEnd = 894352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionAttributeProvider(Object attributeProvider)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionAttributeProvider>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeProvider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionAttributeProvider.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x000441D8 File Offset: 0x000423D8
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionAttributeProvider()
		{
			Il2CppClassPointerStore<ReflectionAttributeProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "ReflectionAttributeProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionAttributeProvider>.NativeClassPtr);
			ReflectionAttributeProvider.NativeFieldInfoPtr__attributeProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReflectionAttributeProvider>.NativeClassPtr, "_attributeProvider");
			ReflectionAttributeProvider.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionAttributeProvider>.NativeClassPtr, 100664849);
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00002B3B File Offset: 0x00000D3B
		public ReflectionAttributeProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x00044230 File Offset: 0x00042430
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x00044264 File Offset: 0x00042464
		public unsafe Object _attributeProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionAttributeProvider.NativeFieldInfoPtr__attributeProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReflectionAttributeProvider.NativeFieldInfoPtr__attributeProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400093A RID: 2362
		private static readonly IntPtr NativeFieldInfoPtr__attributeProvider;

		// Token: 0x0400093B RID: 2363
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;
	}
}
