using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001E9 RID: 489
	[StructLayout(2)]
	public struct StateUnion
	{
		// Token: 0x06002598 RID: 9624 RVA: 0x000CC06C File Offset: 0x000CA26C
		// Note: this type is marked as 'beforefieldinit'.
		static StateUnion()
		{
			Il2CppClassPointerStore<StateUnion>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "StateUnion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StateUnion>.NativeClassPtr);
			StateUnion.NativeFieldInfoPtr_State = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StateUnion>.NativeClassPtr, "State");
			StateUnion.NativeFieldInfoPtr_AllElementsRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StateUnion>.NativeClassPtr, "AllElementsRequired");
			StateUnion.NativeFieldInfoPtr_CurPosIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StateUnion>.NativeClassPtr, "CurPosIndex");
			StateUnion.NativeFieldInfoPtr_NumberOfRunningPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StateUnion>.NativeClassPtr, "NumberOfRunningPos");
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x000CC0EC File Offset: 0x000CA2EC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StateUnion>.NativeClassPtr, ref this));
		}

		// Token: 0x04001DB3 RID: 7603
		private static readonly IntPtr NativeFieldInfoPtr_State;

		// Token: 0x04001DB4 RID: 7604
		private static readonly IntPtr NativeFieldInfoPtr_AllElementsRequired;

		// Token: 0x04001DB5 RID: 7605
		private static readonly IntPtr NativeFieldInfoPtr_CurPosIndex;

		// Token: 0x04001DB6 RID: 7606
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfRunningPos;

		// Token: 0x04001DB7 RID: 7607
		[FieldOffset(0)]
		public int State;

		// Token: 0x04001DB8 RID: 7608
		[FieldOffset(0)]
		public int AllElementsRequired;

		// Token: 0x04001DB9 RID: 7609
		[FieldOffset(0)]
		public int CurPosIndex;

		// Token: 0x04001DBA RID: 7610
		[FieldOffset(0)]
		public int NumberOfRunningPos;
	}
}
