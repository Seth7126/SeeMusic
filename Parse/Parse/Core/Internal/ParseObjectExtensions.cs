using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Parse.Core.Internal
{
	// Token: 0x02000162 RID: 354
	public static class ParseObjectExtensions : Object
	{
		// Token: 0x06000D61 RID: 3425 RVA: 0x000468C8 File Offset: 0x00044AC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1029325, RefRangeEnd = 1029326, XrefRangeStart = 1029322, XrefRangeEnd = 1029325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T FromState<T>(IObjectState state, string defaultClassName) where T : ParseObject
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultClassName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectExtensions.MethodInfoStoreGeneric_FromState_Public_Static_T_IObjectState_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00046938 File Offset: 0x00044B38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1029326, RefRangeEnd = 1029327, XrefRangeStart = 1029326, XrefRangeEnd = 1029326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IObjectState GetState(this ParseObject obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseObjectExtensions.NativeMethodInfoPtr_GetState_Public_Static_IObjectState_ParseObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectState>(intPtr3) : null;
			}
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00046998 File Offset: 0x00044B98
		// Note: this type is marked as 'beforefieldinit'.
		static ParseObjectExtensions()
		{
			Il2CppClassPointerStore<ParseObjectExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseObjectExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseObjectExtensions>.NativeClassPtr);
			ParseObjectExtensions.NativeMethodInfoPtr_FromState_Public_Static_T_IObjectState_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectExtensions>.NativeClassPtr, 100664925);
			ParseObjectExtensions.NativeMethodInfoPtr_GetState_Public_Static_IObjectState_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseObjectExtensions>.NativeClassPtr, 100664926);
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x00002409 File Offset: 0x00000609
		public ParseObjectExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400090A RID: 2314
		private static readonly IntPtr NativeMethodInfoPtr_FromState_Public_Static_T_IObjectState_String_0;

		// Token: 0x0400090B RID: 2315
		private static readonly IntPtr NativeMethodInfoPtr_GetState_Public_Static_IObjectState_ParseObject_0;

		// Token: 0x02000163 RID: 355
		private sealed class MethodInfoStoreGeneric_FromState_Public_Static_T_IObjectState_String_0<T>
		{
			// Token: 0x0400090C RID: 2316
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseObjectExtensions.NativeMethodInfoPtr_FromState_Public_Static_T_IObjectState_String_0, Il2CppClassPointerStore<ParseObjectExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
