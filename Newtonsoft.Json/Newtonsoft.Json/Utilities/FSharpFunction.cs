using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000078 RID: 120
	public class FSharpFunction : Object
	{
		// Token: 0x06000617 RID: 1559 RVA: 0x000225CC File Offset: 0x000207CC
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FSharpFunction(Object instance, MethodCall<Object, Object> invoker)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FSharpFunction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(invoker);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_MethodCall_2_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00022648 File Offset: 0x00020848
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 885189, RefRangeEnd = 885192, XrefRangeStart = 885188, XrefRangeEnd = 885189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Invoke(Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FSharpFunction.NativeMethodInfoPtr_Invoke_Public_Object_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x000226CC File Offset: 0x000208CC
		// Note: this type is marked as 'beforefieldinit'.
		static FSharpFunction()
		{
			Il2CppClassPointerStore<FSharpFunction>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "FSharpFunction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FSharpFunction>.NativeClassPtr);
			FSharpFunction.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpFunction>.NativeClassPtr, "_instance");
			FSharpFunction.NativeFieldInfoPtr__invoker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FSharpFunction>.NativeClassPtr, "_invoker");
			FSharpFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_MethodCall_2_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpFunction>.NativeClassPtr, 100664066);
			FSharpFunction.NativeMethodInfoPtr_Invoke_Public_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FSharpFunction>.NativeClassPtr, 100664067);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00002B3B File Offset: 0x00000D3B
		public FSharpFunction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0002274C File Offset: 0x0002094C
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x00022780 File Offset: 0x00020980
		public unsafe Object _instance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpFunction.NativeFieldInfoPtr__instance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpFunction.NativeFieldInfoPtr__instance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x000227A8 File Offset: 0x000209A8
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x000227DC File Offset: 0x000209DC
		public unsafe MethodCall<Object, Object> _invoker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpFunction.NativeFieldInfoPtr__invoker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FSharpFunction.NativeFieldInfoPtr__invoker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeFieldInfoPtr__instance;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeFieldInfoPtr__invoker;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_MethodCall_2_Object_Object_0;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Object_Il2CppReferenceArray_1_Object_0;
	}
}
