using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Core.Internal;

namespace Parse
{
	// Token: 0x0200001A RID: 26
	public static class ParseCloud : Object
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000130 RID: 304 RVA: 0x000085B4 File Offset: 0x000067B4
		public unsafe static IParseCloudCodeController CloudCodeController
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1009088, RefRangeEnd = 1009090, XrefRangeStart = 1009080, XrefRangeEnd = 1009088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCloud.NativeMethodInfoPtr_get_CloudCodeController_Internal_Static_get_IParseCloudCodeController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCloudCodeController>(intPtr3) : null;
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000085FC File Offset: 0x000067FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009090, XrefRangeEnd = 1009105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<T> CallFunctionAsync<T>(string name, IDictionary<string, Object> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCloud.MethodInfoStoreGeneric_CallFunctionAsync_Public_Static_Task_1_T_String_IDictionary_2_String_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00008674 File Offset: 0x00006874
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009105, XrefRangeEnd = 1009112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<T> CallFunctionAsync<T>(string name, IDictionary<string, Object> parameters, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCloud.MethodInfoStoreGeneric_CallFunctionAsync_Public_Static_Task_1_T_String_IDictionary_2_String_Object_CancellationToken_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00008708 File Offset: 0x00006908
		// Note: this type is marked as 'beforefieldinit'.
		static ParseCloud()
		{
			Il2CppClassPointerStore<ParseCloud>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseCloud");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCloud>.NativeClassPtr);
			ParseCloud.NativeMethodInfoPtr_get_CloudCodeController_Internal_Static_get_IParseCloudCodeController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCloud>.NativeClassPtr, 100663447);
			ParseCloud.NativeMethodInfoPtr_CallFunctionAsync_Public_Static_Task_1_T_String_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCloud>.NativeClassPtr, 100663448);
			ParseCloud.NativeMethodInfoPtr_CallFunctionAsync_Public_Static_Task_1_T_String_IDictionary_2_String_Object_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCloud>.NativeClassPtr, 100663449);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00002409 File Offset: 0x00000609
		public ParseCloud(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_get_CloudCodeController_Internal_Static_get_IParseCloudCodeController_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_CallFunctionAsync_Public_Static_Task_1_T_String_IDictionary_2_String_Object_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_CallFunctionAsync_Public_Static_Task_1_T_String_IDictionary_2_String_Object_CancellationToken_0;

		// Token: 0x0200001B RID: 27
		private sealed class MethodInfoStoreGeneric_CallFunctionAsync_Public_Static_Task_1_T_String_IDictionary_2_String_Object_0<T>
		{
			// Token: 0x040000CD RID: 205
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseCloud.NativeMethodInfoPtr_CallFunctionAsync_Public_Static_Task_1_T_String_IDictionary_2_String_Object_0, Il2CppClassPointerStore<ParseCloud>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001C RID: 28
		private sealed class MethodInfoStoreGeneric_CallFunctionAsync_Public_Static_Task_1_T_String_IDictionary_2_String_Object_CancellationToken_0<T>
		{
			// Token: 0x040000CE RID: 206
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ParseCloud.NativeMethodInfoPtr_CallFunctionAsync_Public_Static_Task_1_T_String_IDictionary_2_String_Object_CancellationToken_0, Il2CppClassPointerStore<ParseCloud>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
