using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace NJsonSchema.Generation
{
	// Token: 0x0200004D RID: 77
	public class ISchemaProcessor : Il2CppObjectBase
	{
		// Token: 0x06000375 RID: 885 RVA: 0x00011158 File Offset: 0x0000F358
		[CallerCount(0)]
		public unsafe virtual void Process(SchemaProcessorContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISchemaProcessor.NativeMethodInfoPtr_Process_Public_Abstract_Virtual_New_Void_SchemaProcessorContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000376 RID: 886 RVA: 0x000111BC File Offset: 0x0000F3BC
		// Note: this type is marked as 'beforefieldinit'.
		static ISchemaProcessor()
		{
			Il2CppClassPointerStore<ISchemaProcessor>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "ISchemaProcessor");
			ISchemaProcessor.NativeMethodInfoPtr_Process_Public_Abstract_Virtual_New_Void_SchemaProcessorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISchemaProcessor>.NativeClassPtr, 100663622);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00002EE1 File Offset: 0x000010E1
		public ISchemaProcessor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Abstract_Virtual_New_Void_SchemaProcessorContext_0;
	}
}
