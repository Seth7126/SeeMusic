using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000A82 RID: 2690
	public class UnityEventQueueSystem
	{
		// Token: 0x060036A6 RID: 13990 RVA: 0x000AF3D0 File Offset: 0x000AD5D0
		public static string GenerateEventIdForPayload(string eventPayloadName)
		{
			Il2CppStructArray<byte> il2CppStructArray = Guid.NewGuid().ToByteArray();
			string text = "REGISTER_EVENT_ID(0x{0:X2}{1:X2}{2:X2}{3:X2}{4:X2}{5:X2}{6:X2}{7:X2}ULL,0x{8:X2}{9:X2}{10:X2}{11:X2}{12:X2}{13:X2}{14:X2}{15:X2}ULL,{16})";
			Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(17L);
			il2CppReferenceArray[0] = il2CppStructArray[0];
			il2CppReferenceArray[1] = il2CppStructArray[1];
			il2CppReferenceArray[2] = il2CppStructArray[2];
			il2CppReferenceArray[3] = il2CppStructArray[3];
			il2CppReferenceArray[4] = il2CppStructArray[4];
			il2CppReferenceArray[5] = il2CppStructArray[5];
			il2CppReferenceArray[6] = il2CppStructArray[6];
			il2CppReferenceArray[7] = il2CppStructArray[7];
			il2CppReferenceArray[8] = il2CppStructArray[8];
			il2CppReferenceArray[9] = il2CppStructArray[9];
			il2CppReferenceArray[10] = il2CppStructArray[10];
			il2CppReferenceArray[11] = il2CppStructArray[11];
			il2CppReferenceArray[12] = il2CppStructArray[12];
			il2CppReferenceArray[13] = il2CppStructArray[13];
			il2CppReferenceArray[14] = il2CppStructArray[14];
			il2CppReferenceArray[15] = il2CppStructArray[15];
			il2CppReferenceArray[16] = eventPayloadName;
			return string.Format(text, il2CppReferenceArray);
		}

		// Token: 0x060036A7 RID: 13991 RVA: 0x000AF4C5 File Offset: 0x000AD6C5
		public static IntPtr GetGlobalEventQueue()
		{
			return UnityEventQueueSystem.GetGlobalEventQueueDelegateField();
		}

		// Token: 0x04002453 RID: 9299
		private static readonly UnityEventQueueSystem.GetGlobalEventQueueDelegate GetGlobalEventQueueDelegateField = IL2CPP.ResolveICall<UnityEventQueueSystem.GetGlobalEventQueueDelegate>("UnityEngine.UnityEventQueueSystem::GetGlobalEventQueue");

		// Token: 0x02000A83 RID: 2691
		// (Invoke) Token: 0x060036AA RID: 13994
		private delegate IntPtr GetGlobalEventQueueDelegate();
	}
}
