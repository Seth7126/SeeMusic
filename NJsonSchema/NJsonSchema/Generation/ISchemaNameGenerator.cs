using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace NJsonSchema.Generation
{
	// Token: 0x0200004C RID: 76
	public class ISchemaNameGenerator : Il2CppObjectBase
	{
		// Token: 0x06000372 RID: 882 RVA: 0x000110BC File Offset: 0x0000F2BC
		[CallerCount(0)]
		public unsafe virtual string Generate(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISchemaNameGenerator.NativeMethodInfoPtr_Generate_Public_Abstract_Virtual_New_String_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00011129 File Offset: 0x0000F329
		// Note: this type is marked as 'beforefieldinit'.
		static ISchemaNameGenerator()
		{
			Il2CppClassPointerStore<ISchemaNameGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "ISchemaNameGenerator");
			ISchemaNameGenerator.NativeMethodInfoPtr_Generate_Public_Abstract_Virtual_New_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISchemaNameGenerator>.NativeClassPtr, 100663621);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00002EE1 File Offset: 0x000010E1
		public ISchemaNameGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_Abstract_Virtual_New_String_Type_0;
	}
}
