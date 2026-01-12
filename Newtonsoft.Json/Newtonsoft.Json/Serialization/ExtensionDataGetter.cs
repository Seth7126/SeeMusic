using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000D8 RID: 216
	public sealed class ExtensionDataGetter : MulticastDelegate
	{
		// Token: 0x06000997 RID: 2455 RVA: 0x00034C30 File Offset: 0x00032E30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890079, RefRangeEnd = 890080, XrefRangeStart = 890067, XrefRangeEnd = 890079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExtensionDataGetter(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionDataGetter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataGetter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00034CA8 File Offset: 0x00032EA8
		[CallerCount(0)]
		public unsafe IEnumerable<KeyValuePair<Object, Object>> Invoke(Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataGetter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IEnumerable_1_KeyValuePair_2_Object_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<KeyValuePair<Object, Object>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00034D18 File Offset: 0x00032F18
		// Note: this type is marked as 'beforefieldinit'.
		static ExtensionDataGetter()
		{
			Il2CppClassPointerStore<ExtensionDataGetter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "ExtensionDataGetter");
			ExtensionDataGetter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataGetter>.NativeClassPtr, 100664499);
			ExtensionDataGetter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_IEnumerable_1_KeyValuePair_2_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataGetter>.NativeClassPtr, 100664500);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0001EFF8 File Offset: 0x0001D1F8
		public ExtensionDataGetter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00034D66 File Offset: 0x00032F66
		public static implicit operator ExtensionDataGetter(Func<Object, IEnumerable<KeyValuePair<Object, Object>>> A_0)
		{
			return DelegateSupport.ConvertDelegate<ExtensionDataGetter>(A_0);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00034D6E File Offset: 0x00032F6E
		public static ExtensionDataGetter operator +(ExtensionDataGetter A_0, ExtensionDataGetter A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ExtensionDataGetter>();
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00034D7C File Offset: 0x00032F7C
		public static ExtensionDataGetter operator -(ExtensionDataGetter A_0, ExtensionDataGetter A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ExtensionDataGetter>();
			}
			return delegate2;
		}

		// Token: 0x04000757 RID: 1879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000758 RID: 1880
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_IEnumerable_1_KeyValuePair_2_Object_Object_Object_0;
	}
}
