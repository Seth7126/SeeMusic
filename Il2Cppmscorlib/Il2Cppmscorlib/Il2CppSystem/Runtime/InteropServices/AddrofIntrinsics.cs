using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000555 RID: 1365
	public static class AddrofIntrinsics : Object
	{
		// Token: 0x060042A2 RID: 17058 RVA: 0x00169200 File Offset: 0x00167400
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1336029, RefRangeEnd = 1336030, XrefRangeStart = 1336026, XrefRangeEnd = 1336029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr AddrOf<T>(T ftn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = ftn;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref ftn;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AddrofIntrinsics.MethodInfoStoreGeneric_AddrOf_Internal_Static_IntPtr_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060042A3 RID: 17059 RVA: 0x00169296 File Offset: 0x00167496
		// Note: this type is marked as 'beforefieldinit'.
		static AddrofIntrinsics()
		{
			Il2CppClassPointerStore<AddrofIntrinsics>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "AddrofIntrinsics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AddrofIntrinsics>.NativeClassPtr);
			AddrofIntrinsics.NativeMethodInfoPtr_AddrOf_Internal_Static_IntPtr_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AddrofIntrinsics>.NativeClassPtr, 100672179);
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x0000215C File Offset: 0x0000035C
		public AddrofIntrinsics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040037F5 RID: 14325
		private static readonly IntPtr NativeMethodInfoPtr_AddrOf_Internal_Static_IntPtr_T_0;

		// Token: 0x02000556 RID: 1366
		private sealed class MethodInfoStoreGeneric_AddrOf_Internal_Static_IntPtr_T_0<T>
		{
			// Token: 0x040037F6 RID: 14326
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AddrofIntrinsics.NativeMethodInfoPtr_AddrOf_Internal_Static_IntPtr_T_0, Il2CppClassPointerStore<AddrofIntrinsics>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
