using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;

namespace NJsonSchema
{
	// Token: 0x0200000E RID: 14
	public class ITypeNameGenerator : Il2CppObjectBase
	{
		// Token: 0x0600003B RID: 59 RVA: 0x000031B4 File Offset: 0x000013B4
		[CallerCount(0)]
		public unsafe virtual string Generate(JsonSchema schema, string typeNameHint, IEnumerable<string> reservedTypeNames)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeNameHint);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reservedTypeNames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITypeNameGenerator.NativeMethodInfoPtr_Generate_Public_Abstract_Virtual_New_String_JsonSchema_String_IEnumerable_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003251 File Offset: 0x00001451
		// Note: this type is marked as 'beforefieldinit'.
		static ITypeNameGenerator()
		{
			Il2CppClassPointerStore<ITypeNameGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "ITypeNameGenerator");
			ITypeNameGenerator.NativeMethodInfoPtr_Generate_Public_Abstract_Virtual_New_String_JsonSchema_String_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITypeNameGenerator>.NativeClassPtr, 100663325);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002EE1 File Offset: 0x000010E1
		public ITypeNameGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_Abstract_Virtual_New_String_JsonSchema_String_IEnumerable_1_String_0;
	}
}
