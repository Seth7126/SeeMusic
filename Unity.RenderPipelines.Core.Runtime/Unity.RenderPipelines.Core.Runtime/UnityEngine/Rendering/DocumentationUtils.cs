using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Rendering
{
	// Token: 0x020000FC RID: 252
	public static class DocumentationUtils : Object
	{
		// Token: 0x06000BE5 RID: 3045 RVA: 0x00038874 File Offset: 0x00036A74
		[CallerCount(0)]
		public unsafe static string GetHelpURL<TEnum>(TEnum mask = default(TEnum)) where TEnum : new()
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TEnum).IsValueType)
				{
					TEnum tenum = mask;
					intPtr = ((tenum is string) ? IL2CPP.ManagedStringToIl2Cpp(tenum as string) : IL2CPP.Il2CppObjectBaseToPtr(tenum as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref mask;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DocumentationUtils.MethodInfoStoreGeneric_GetHelpURL_Public_Static_String_TEnum_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.Il2CppStringToManaged(intPtr2);
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00038905 File Offset: 0x00036B05
		// Note: this type is marked as 'beforefieldinit'.
		static DocumentationUtils()
		{
			Il2CppClassPointerStore<DocumentationUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DocumentationUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DocumentationUtils>.NativeClassPtr);
			DocumentationUtils.NativeMethodInfoPtr_GetHelpURL_Public_Static_String_TEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DocumentationUtils>.NativeClassPtr, 100664515);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DocumentationUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeMethodInfoPtr_GetHelpURL_Public_Static_String_TEnum_0;

		// Token: 0x020000FD RID: 253
		private sealed class MethodInfoStoreGeneric_GetHelpURL_Public_Static_String_TEnum_0<TEnum>
		{
			// Token: 0x04000884 RID: 2180
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DocumentationUtils.NativeMethodInfoPtr_GetHelpURL_Public_Static_String_TEnum_0, Il2CppClassPointerStore<DocumentationUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}
	}
}
