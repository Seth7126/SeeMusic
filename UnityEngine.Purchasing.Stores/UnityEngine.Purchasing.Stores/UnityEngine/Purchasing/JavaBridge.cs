using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200005D RID: 93
	public class JavaBridge : AndroidJavaProxy
	{
		// Token: 0x06000398 RID: 920 RVA: 0x00011F60 File Offset: 0x00010160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064510, XrefRangeEnd = 1064517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JavaBridge(IUnityCallback forwardTo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JavaBridge>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(forwardTo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JavaBridge.NativeMethodInfoPtr__ctor_Public_Void_IUnityCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00011FC4 File Offset: 0x000101C4
		// Note: this type is marked as 'beforefieldinit'.
		static JavaBridge()
		{
			Il2CppClassPointerStore<JavaBridge>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "JavaBridge");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JavaBridge>.NativeClassPtr);
			JavaBridge.NativeFieldInfoPtr_forwardTo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JavaBridge>.NativeClassPtr, "forwardTo");
			JavaBridge.NativeMethodInfoPtr__ctor_Public_Void_IUnityCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JavaBridge>.NativeClassPtr, 100663617);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00007464 File Offset: 0x00005664
		public JavaBridge(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0001201C File Offset: 0x0001021C
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00012050 File Offset: 0x00010250
		public unsafe IUnityCallback forwardTo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JavaBridge.NativeFieldInfoPtr_forwardTo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUnityCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JavaBridge.NativeFieldInfoPtr_forwardTo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400021A RID: 538
		private static readonly IntPtr NativeFieldInfoPtr_forwardTo;

		// Token: 0x0400021B RID: 539
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IUnityCallback_0;
	}
}
