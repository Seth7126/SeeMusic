using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem
{
	// Token: 0x02000229 RID: 553
	public class ModifierSpec : Il2CppObjectBase
	{
		// Token: 0x06001B8D RID: 7053 RVA: 0x000A5988 File Offset: 0x000A3B88
		[CallerCount(0)]
		public unsafe virtual Type Resolve(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ModifierSpec.NativeMethodInfoPtr_Resolve_Public_Abstract_Virtual_New_Type_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000A5A00 File Offset: 0x000A3C00
		[CallerCount(0)]
		public unsafe virtual StringBuilder Append(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ModifierSpec.NativeMethodInfoPtr_Append_Public_Abstract_Virtual_New_StringBuilder_StringBuilder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x000A5A78 File Offset: 0x000A3C78
		// Note: this type is marked as 'beforefieldinit'.
		static ModifierSpec()
		{
			Il2CppClassPointerStore<ModifierSpec>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ModifierSpec");
			ModifierSpec.NativeMethodInfoPtr_Resolve_Public_Abstract_Virtual_New_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifierSpec>.NativeClassPtr, 100667550);
			ModifierSpec.NativeMethodInfoPtr_Append_Public_Abstract_Virtual_New_StringBuilder_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModifierSpec>.NativeClassPtr, 100667551);
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x000068BA File Offset: 0x00004ABA
		public ModifierSpec(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001AD5 RID: 6869
		private static readonly IntPtr NativeMethodInfoPtr_Resolve_Public_Abstract_Virtual_New_Type_Type_0;

		// Token: 0x04001AD6 RID: 6870
		private static readonly IntPtr NativeMethodInfoPtr_Append_Public_Abstract_Virtual_New_StringBuilder_StringBuilder_0;
	}
}
