using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000D7 RID: 215
	public sealed class ExtensionDataSetter : MulticastDelegate
	{
		// Token: 0x06000990 RID: 2448 RVA: 0x00034AB4 File Offset: 0x00032CB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890066, RefRangeEnd = 890067, XrefRangeStart = 890054, XrefRangeEnd = 890066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExtensionDataSetter(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionDataSetter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataSetter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x00034B2C File Offset: 0x00032D2C
		[CallerCount(0)]
		public unsafe void Invoke(Object o, string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataSetter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00034BB8 File Offset: 0x00032DB8
		// Note: this type is marked as 'beforefieldinit'.
		static ExtensionDataSetter()
		{
			Il2CppClassPointerStore<ExtensionDataSetter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "ExtensionDataSetter");
			ExtensionDataSetter.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataSetter>.NativeClassPtr, 100664497);
			ExtensionDataSetter.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataSetter>.NativeClassPtr, 100664498);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0001EFF8 File Offset: 0x0001D1F8
		public ExtensionDataSetter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x00034C06 File Offset: 0x00032E06
		public static implicit operator ExtensionDataSetter(Action<Object, string, Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<ExtensionDataSetter>(A_0);
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00034C0E File Offset: 0x00032E0E
		public static ExtensionDataSetter operator +(ExtensionDataSetter A_0, ExtensionDataSetter A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ExtensionDataSetter>();
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00034C1C File Offset: 0x00032E1C
		public static ExtensionDataSetter operator -(ExtensionDataSetter A_0, ExtensionDataSetter A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ExtensionDataSetter>();
			}
			return delegate2;
		}

		// Token: 0x04000755 RID: 1877
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000756 RID: 1878
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_String_Object_0;
	}
}
