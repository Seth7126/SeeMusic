using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Uniject;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000066 RID: 102
	public class ScriptingUnityCallback : Object
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x00013390 File Offset: 0x00011590
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptingUnityCallback(IUnityCallback forwardTo, IUtil util)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptingUnityCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(forwardTo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptingUnityCallback.NativeMethodInfoPtr__ctor_Public_Void_IUnityCallback_IUtil_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001340C File Offset: 0x0001160C
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptingUnityCallback()
		{
			Il2CppClassPointerStore<ScriptingUnityCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ScriptingUnityCallback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptingUnityCallback>.NativeClassPtr);
			ScriptingUnityCallback.NativeFieldInfoPtr_forwardTo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingUnityCallback>.NativeClassPtr, "forwardTo");
			ScriptingUnityCallback.NativeFieldInfoPtr_util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptingUnityCallback>.NativeClassPtr, "util");
			ScriptingUnityCallback.NativeMethodInfoPtr__ctor_Public_Void_IUnityCallback_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptingUnityCallback>.NativeClassPtr, 100663645);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00002510 File Offset: 0x00000710
		public ScriptingUnityCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00013478 File Offset: 0x00011678
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x000134AC File Offset: 0x000116AC
		public unsafe IUnityCallback forwardTo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingUnityCallback.NativeFieldInfoPtr_forwardTo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUnityCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingUnityCallback.NativeFieldInfoPtr_forwardTo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x000134D4 File Offset: 0x000116D4
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x00013508 File Offset: 0x00011708
		public unsafe IUtil util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingUnityCallback.NativeFieldInfoPtr_util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptingUnityCallback.NativeFieldInfoPtr_util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeFieldInfoPtr_forwardTo;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeFieldInfoPtr_util;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IUnityCallback_IUtil_0;
	}
}
