using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Parse.Analytics.Internal
{
	// Token: 0x02000164 RID: 356
	public class IParseAnalyticsController : Il2CppObjectBase
	{
		// Token: 0x06000D66 RID: 3430 RVA: 0x00046A44 File Offset: 0x00044C44
		[CallerCount(0)]
		public unsafe virtual Task TrackEventAsync(string name, IDictionary<string, string> dimensions, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dimensions);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseAnalyticsController.NativeMethodInfoPtr_TrackEventAsync_Public_Abstract_Virtual_New_Task_String_IDictionary_2_String_String_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x00046B0C File Offset: 0x00044D0C
		[CallerCount(0)]
		public unsafe virtual Task TrackAppOpenedAsync(string pushHash, string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pushHash);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IParseAnalyticsController.NativeMethodInfoPtr_TrackAppOpenedAsync_Public_Abstract_Virtual_New_Task_String_String_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00046BBC File Offset: 0x00044DBC
		// Note: this type is marked as 'beforefieldinit'.
		static IParseAnalyticsController()
		{
			Il2CppClassPointerStore<IParseAnalyticsController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Analytics.Internal", "IParseAnalyticsController");
			IParseAnalyticsController.NativeMethodInfoPtr_TrackEventAsync_Public_Abstract_Virtual_New_Task_String_IDictionary_2_String_String_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseAnalyticsController>.NativeClassPtr, 100664927);
			IParseAnalyticsController.NativeMethodInfoPtr_TrackAppOpenedAsync_Public_Abstract_Virtual_New_Task_String_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IParseAnalyticsController>.NativeClassPtr, 100664928);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x000072A0 File Offset: 0x000054A0
		public IParseAnalyticsController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeMethodInfoPtr_TrackEventAsync_Public_Abstract_Virtual_New_Task_String_IDictionary_2_String_String_String_CancellationToken_0;

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeMethodInfoPtr_TrackAppOpenedAsync_Public_Abstract_Virtual_New_Task_String_String_CancellationToken_0;
	}
}
