using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace MakeIt.Random
{
	// Token: 0x02000019 RID: 25
	public class IDiceGenerator : Il2CppObjectBase
	{
		// Token: 0x06000128 RID: 296 RVA: 0x00008B10 File Offset: 0x00006D10
		[CallerCount(0)]
		public unsafe virtual int Roll()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDiceGenerator.NativeMethodInfoPtr_Roll_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00008B6C File Offset: 0x00006D6C
		public unsafe virtual Il2CppStructArray<int> dice
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDiceGenerator.NativeMethodInfoPtr_get_dice_Public_Abstract_Virtual_New_get_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00008BD0 File Offset: 0x00006DD0
		public unsafe virtual Il2CppStructArray<int> discardedDice
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDiceGenerator.NativeMethodInfoPtr_get_discardedDice_Public_Abstract_Virtual_New_get_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00008C34 File Offset: 0x00006E34
		// Note: this type is marked as 'beforefieldinit'.
		static IDiceGenerator()
		{
			Il2CppClassPointerStore<IDiceGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "IDiceGenerator");
			IDiceGenerator.NativeMethodInfoPtr_Roll_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDiceGenerator>.NativeClassPtr, 100663491);
			IDiceGenerator.NativeMethodInfoPtr_get_dice_Public_Abstract_Virtual_New_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDiceGenerator>.NativeClassPtr, 100663492);
			IDiceGenerator.NativeMethodInfoPtr_get_discardedDice_Public_Abstract_Virtual_New_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDiceGenerator>.NativeClassPtr, 100663493);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000021DE File Offset: 0x000003DE
		public IDiceGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_Roll_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_get_dice_Public_Abstract_Virtual_New_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr_get_discardedDice_Public_Abstract_Virtual_New_get_Il2CppStructArray_1_Int32_0;
	}
}
